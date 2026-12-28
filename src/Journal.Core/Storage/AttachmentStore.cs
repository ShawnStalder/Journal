using Journal.Core.Models;

namespace Journal.Core.Storage;

public sealed class AttachmentStore : IAttachmentStore
{
    private readonly JournalLocations _locations;

    public AttachmentStore(JournalLocations locations)
    {
        _locations = locations;
    }

    public IReadOnlyList<JournalAttachment> GetAttachments(string journalName)
    {
        var folder = _locations.GetAttachmentsFolder(journalName);
        if (!Directory.Exists(folder))
        {
            return [];
        }

        return new DirectoryInfo(folder)
            .EnumerateFiles()
            .Where(file => !IsHiddenOrSystem(file))
            .Select(file => CreateAttachment(file))
            .OrderByDescending(attachment => attachment.AddedOn)
            .ThenBy(attachment => attachment.FileName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public JournalAttachment AddAttachment(string journalName, string fileName, Stream content)
    {
        var extension = FileNameSanitizer.Sanitize(Path.GetExtension(fileName));
        if (extension.Length > 0)
        {
            extension = $".{extension}";
        }

        var baseName = FileNameSanitizer.Sanitize(Path.GetFileNameWithoutExtension(fileName));
        if (baseName.Length == 0)
        {
            baseName = "Attachment";
        }

        var folder = _locations.GetAttachmentsFolder(journalName);
        Directory.CreateDirectory(folder);
        var path = FileNameSanitizer.GetUniquePath(folder, baseName, extension);

        using (var destination = File.Create(path))
        {
            content.CopyTo(destination);
        }

        return CreateAttachment(new FileInfo(path));
    }

    public void DeleteAttachment(JournalAttachment attachment)
    {
        File.Delete(attachment.FilePath);
    }

    private static JournalAttachment CreateAttachment(FileInfo file)
    {
        return new JournalAttachment(file.Name, file.FullName, file.Length, file.LastWriteTime);
    }

    // Explorer drops files such as Thumbs.db and desktop.ini that the user never attached.
    private static bool IsHiddenOrSystem(FileInfo file)
    {
        return (file.Attributes & (FileAttributes.Hidden | FileAttributes.System)) != 0;
    }
}
