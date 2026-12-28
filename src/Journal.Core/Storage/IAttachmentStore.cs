using Journal.Core.Models;

namespace Journal.Core.Storage;

public interface IAttachmentStore
{
    /// <summary>Returns every attachment in the journal, newest first.</summary>
    IReadOnlyList<JournalAttachment> GetAttachments(string journalName);

    JournalAttachment AddAttachment(string journalName, string fileName, Stream content);

    void DeleteAttachment(JournalAttachment attachment);
}
