using System.Globalization;

namespace Journal.Core.Rendering;

public static class FileSizeFormatter
{
    private static readonly string[] Units = ["KB", "MB", "GB", "TB"];

    public static string Format(long sizeInBytes)
    {
        if (sizeInBytes < 1024)
        {
            return $"{sizeInBytes} B";
        }

        var size = (double)sizeInBytes;
        var unitIndex = -1;
        while (size >= 1024 && unitIndex < Units.Length - 1)
        {
            size /= 1024;
            unitIndex++;
        }

        var format = size < 10 ? "0.#" : "0";
        return $"{size.ToString(format, CultureInfo.InvariantCulture)} {Units[unitIndex]}";
    }
}
