namespace Journal.Core.Models;

public sealed record JournalAttachment(string FileName, string FilePath, long SizeInBytes, DateTime AddedOn);
