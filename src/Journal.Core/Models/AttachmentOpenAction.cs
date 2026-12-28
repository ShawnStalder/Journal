namespace Journal.Core.Models;

public enum AttachmentOpenAction
{
    /// <summary>Open with the file's default application.</summary>
    DefaultApplication,

    /// <summary>Open in a text editor, because the default action would run the script.</summary>
    TextEditor,

    /// <summary>Only show the file in Explorer, because opening it would run a program.</summary>
    ShowInFolder
}
