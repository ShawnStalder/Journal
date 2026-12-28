using Journal.Core.Storage;
using Journal.Tests.TestSupport;

namespace Journal.Tests;

public sealed class AttachmentStoreTests
{
    [Theory]
    [InlineData("Deploy.ps1")]
    [InlineData("data.csv")]
    [InlineData("Dockerfile")]
    public void AddAttachment_KeepsTheOriginalFileName(string fileName)
    {
        using var root = new TemporaryJournalRoot();
        var journal = root.CreateJournal();
        var store = new AttachmentStore(root.Locations);

        var attachment = store.AddAttachment(journal, fileName, new MemoryStream([1, 2, 3]));

        Assert.Equal(fileName, attachment.FileName);
        Assert.Equal(Path.Combine(root.Path, journal, "Attachments"), Path.GetDirectoryName(attachment.FilePath));
        Assert.Equal([1, 2, 3], File.ReadAllBytes(attachment.FilePath));
        Assert.Equal(3, attachment.SizeInBytes);
    }

    [Fact]
    public void AddAttachment_KeepsBothFilesWhenTheNameIsAlreadyUsed()
    {
        using var root = new TemporaryJournalRoot();
        var journal = root.CreateJournal();
        var store = new AttachmentStore(root.Locations);

        var first = store.AddAttachment(journal, "Deploy.ps1", new MemoryStream([1]));
        var second = store.AddAttachment(journal, "Deploy.ps1", new MemoryStream([2]));

        Assert.NotEqual(first.FilePath, second.FilePath);
        Assert.Equal("Deploy (2).ps1", second.FileName);
        Assert.Equal(2, store.GetAttachments(journal).Count);
    }

    [Fact]
    public void AddAttachment_UsesAFallbackNameWhenNothingIsLeftAfterCleaning()
    {
        using var root = new TemporaryJournalRoot();
        var journal = root.CreateJournal();
        var store = new AttachmentStore(root.Locations);

        var attachment = store.AddAttachment(journal, "...txt", new MemoryStream([1]));

        Assert.Equal("Attachment.txt", attachment.FileName);
    }

    [Fact]
    public void AddAttachment_CreatesTheFolderForJournalsThatPredateAttachments()
    {
        using var root = new TemporaryJournalRoot();
        var journal = root.CreateJournal();
        Directory.Delete(root.Locations.GetAttachmentsFolder(journal));
        var store = new AttachmentStore(root.Locations);

        var attachment = store.AddAttachment(journal, "notes.txt", new MemoryStream([1]));

        Assert.True(File.Exists(attachment.FilePath));
    }

    [Fact]
    public void GetAttachments_ReturnsNothingWhenTheFolderIsMissing()
    {
        using var root = new TemporaryJournalRoot();
        var journal = root.CreateJournal();
        Directory.Delete(root.Locations.GetAttachmentsFolder(journal));
        var store = new AttachmentStore(root.Locations);

        Assert.Empty(store.GetAttachments(journal));
    }

    [Fact]
    public void GetAttachments_ReturnsNewestFirst()
    {
        using var root = new TemporaryJournalRoot();
        var journal = root.CreateJournal();
        var store = new AttachmentStore(root.Locations);
        var older = store.AddAttachment(journal, "older.txt", new MemoryStream([1]));
        var newer = store.AddAttachment(journal, "newer.txt", new MemoryStream([1]));
        File.SetLastWriteTime(older.FilePath, new DateTime(2026, 1, 1));
        File.SetLastWriteTime(newer.FilePath, new DateTime(2026, 2, 1));

        var names = store.GetAttachments(journal).Select(attachment => attachment.FileName);

        Assert.Equal(["newer.txt", "older.txt"], names);
    }

    [Fact]
    public void GetAttachments_IgnoresHiddenFiles()
    {
        using var root = new TemporaryJournalRoot();
        var journal = root.CreateJournal();
        var thumbsPath = Path.Combine(root.Locations.GetAttachmentsFolder(journal), "Thumbs.db");
        File.WriteAllText(thumbsPath, "x");
        File.SetAttributes(thumbsPath, FileAttributes.Hidden);
        var store = new AttachmentStore(root.Locations);
        store.AddAttachment(journal, "Deploy.ps1", new MemoryStream([1]));

        var attachment = Assert.Single(store.GetAttachments(journal));

        Assert.Equal("Deploy.ps1", attachment.FileName);
    }

    [Fact]
    public void DeleteAttachment_RemovesTheFile()
    {
        using var root = new TemporaryJournalRoot();
        var journal = root.CreateJournal();
        var store = new AttachmentStore(root.Locations);
        var attachment = store.AddAttachment(journal, "Deploy.ps1", new MemoryStream([1]));

        store.DeleteAttachment(attachment);

        Assert.False(File.Exists(attachment.FilePath));
    }
}
