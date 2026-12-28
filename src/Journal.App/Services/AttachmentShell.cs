using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using Journal.Core.Models;
using Journal.Core.Rendering;
using Microsoft.Win32;

namespace Journal.App.Services;

/// <summary>Windows shell operations for journal files: choosing attachments, opening them and showing files in Explorer.</summary>
public interface IAttachmentShell
{
    /// <summary>Lets the user choose files to attach; returns their paths, or an empty list if they cancel.</summary>
    IReadOnlyList<string> ChooseFiles();

    /// <summary>Opens the attachment as <see cref="AttachmentOpenPolicy"/> allows. Problems are shown to the user.</summary>
    void Open(JournalAttachment attachment);

    void ShowInFolder(JournalAttachment attachment);

    void ShowInFolder(JournalImage image);
}

public sealed class AttachmentShell : IAttachmentShell
{
    public IReadOnlyList<string> ChooseFiles()
    {
        var dialog = new OpenFileDialog
        {
            Title = "Attach files",
            Filter = "All files (*.*)|*.*",
            Multiselect = true
        };

        var owner = System.Windows.Application.Current.Windows
            .OfType<Window>()
            .FirstOrDefault(window => window.IsActive);
        var isChosen = owner is null ? dialog.ShowDialog() : dialog.ShowDialog(owner);
        return isChosen == true ? dialog.FileNames : [];
    }

    public void Open(JournalAttachment attachment)
    {
        switch (AttachmentOpenPolicy.GetOpenAction(attachment.FileName))
        {
            case AttachmentOpenAction.TextEditor:
                StartProcess(attachment.FilePath, CreateTextEditorStart(attachment.FilePath));
                break;
            case AttachmentOpenAction.ShowInFolder:
                ShowInFolder(attachment);
                break;
            default:
                StartProcess(attachment.FilePath, new ProcessStartInfo(attachment.FilePath) { UseShellExecute = true });
                break;
        }
    }

    public void ShowInFolder(JournalAttachment attachment)
    {
        SelectInExplorer(attachment.FilePath);
    }

    public void ShowInFolder(JournalImage image)
    {
        SelectInExplorer(image.FilePath);
    }

    private static void SelectInExplorer(string filePath)
    {
        StartProcess(filePath, new ProcessStartInfo("explorer.exe", $"/select,\"{filePath}\""));
    }

    private static ProcessStartInfo CreateTextEditorStart(string filePath)
    {
        var startInfo = new ProcessStartInfo("notepad.exe");
        startInfo.ArgumentList.Add(filePath);
        return startInfo;
    }

    private static void StartProcess(string filePath, ProcessStartInfo startInfo)
    {
        var fileName = Path.GetFileName(filePath);
        if (!File.Exists(filePath))
        {
            ShowWarning($"'{fileName}' could not be found. It may have been moved or deleted.");
            return;
        }

        try
        {
            Process.Start(startInfo);
        }
        catch (Win32Exception exception)
        {
            ShowWarning($"'{fileName}' could not be opened: {exception.Message}");
        }
    }

    private static void ShowWarning(string message)
    {
        System.Windows.MessageBox.Show(message, "Journal", MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}
