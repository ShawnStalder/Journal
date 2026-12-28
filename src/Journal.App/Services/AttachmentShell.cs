using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using Journal.Core.Models;
using Journal.Core.Rendering;
using Microsoft.Win32;

namespace Journal.App.Services;

/// <summary>Windows shell operations for attachments: choosing files, opening them and showing them in Explorer.</summary>
public interface IAttachmentShell
{
    /// <summary>Lets the user choose files to attach; returns their paths, or an empty list if they cancel.</summary>
    IReadOnlyList<string> ChooseFiles();

    /// <summary>Opens the attachment as <see cref="AttachmentOpenPolicy"/> allows. Problems are shown to the user.</summary>
    void Open(JournalAttachment attachment);

    void ShowInFolder(JournalAttachment attachment);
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
                StartProcess(attachment, CreateTextEditorStart(attachment.FilePath));
                break;
            case AttachmentOpenAction.ShowInFolder:
                ShowInFolder(attachment);
                break;
            default:
                StartProcess(attachment, new ProcessStartInfo(attachment.FilePath) { UseShellExecute = true });
                break;
        }
    }

    public void ShowInFolder(JournalAttachment attachment)
    {
        StartProcess(attachment, new ProcessStartInfo("explorer.exe", $"/select,\"{attachment.FilePath}\""));
    }

    private static ProcessStartInfo CreateTextEditorStart(string filePath)
    {
        var startInfo = new ProcessStartInfo("notepad.exe");
        startInfo.ArgumentList.Add(filePath);
        return startInfo;
    }

    private static void StartProcess(JournalAttachment attachment, ProcessStartInfo startInfo)
    {
        if (!File.Exists(attachment.FilePath))
        {
            ShowWarning($"'{attachment.FileName}' could not be found. It may have been moved or deleted.");
            return;
        }

        try
        {
            Process.Start(startInfo);
        }
        catch (Win32Exception exception)
        {
            ShowWarning($"'{attachment.FileName}' could not be opened: {exception.Message}");
        }
    }

    private static void ShowWarning(string message)
    {
        System.Windows.MessageBox.Show(message, "Journal", MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}
