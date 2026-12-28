using Journal.Core.Storage;
using Journal.Tests.TestSupport;

namespace Journal.Tests;

public sealed class JournalWatcherTests
{
    [Fact]
    public void Changed_IsRaisedWhenAnImageIsRenamed()
    {
        using var root = new TemporaryJournalRoot();
        var journal = root.CreateJournal();
        var store = new ImageStore(root.Locations);
        var image = store.AddImage(journal, "shot.png", new MemoryStream([1]));
        using var changed = new ManualResetEventSlim();
        using var watcher = new JournalWatcherFactory(root.Locations).Watch(journal);
        watcher.Changed += changed.Set;

        File.Move(image.FilePath, Path.Combine(root.Locations.GetImagesFolder(journal), "diagram.png"));

        Assert.True(changed.Wait(TimeSpan.FromSeconds(10)));
    }
}
