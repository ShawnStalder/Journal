using Journal.Core.Rendering;

namespace Journal.Tests;

public sealed class FileSizeFormatterTests
{
    [Theory]
    [InlineData(0, "0 B")]
    [InlineData(1023, "1023 B")]
    [InlineData(1024, "1 KB")]
    [InlineData(1536, "1.5 KB")]
    [InlineData(20 * 1024, "20 KB")]
    [InlineData(5L * 1024 * 1024, "5 MB")]
    [InlineData(3L * 1024 * 1024 * 1024, "3 GB")]
    public void Format_UsesTheLargestFittingUnit(long sizeInBytes, string expected)
    {
        Assert.Equal(expected, FileSizeFormatter.Format(sizeInBytes));
    }
}
