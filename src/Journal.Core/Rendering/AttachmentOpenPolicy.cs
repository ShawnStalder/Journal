using Journal.Core.Models;

namespace Journal.Core.Rendering;

/// <summary>
/// Decides how an attachment is opened. Attachments live on a shared folder, so a double-click must never run a
/// script or program: scripts open as text and programs are only shown in Explorer.
/// </summary>
public static class AttachmentOpenPolicy
{
    private static readonly HashSet<string> ScriptExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".ps1", ".psm1", ".psd1", ".ps1xml", ".bat", ".cmd", ".vbs", ".vbe", ".js", ".jse", ".wsf", ".wsh",
        ".reg", ".py", ".sh", ".inf"
    };

    private static readonly HashSet<string> ProgramExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".exe", ".com", ".scr", ".msi", ".msp", ".msix", ".appx", ".appinstaller", ".cpl", ".hta", ".jar", ".lnk",
        ".pif", ".url", ".application", ".gadget", ".msc", ".scf", ".dll", ".sys", ".ocx"
    };

    public static AttachmentOpenAction GetOpenAction(string fileName)
    {
        var extension = Path.GetExtension(fileName);
        if (ScriptExtensions.Contains(extension))
        {
            return AttachmentOpenAction.TextEditor;
        }

        if (ProgramExtensions.Contains(extension))
        {
            return AttachmentOpenAction.ShowInFolder;
        }

        return AttachmentOpenAction.DefaultApplication;
    }
}
