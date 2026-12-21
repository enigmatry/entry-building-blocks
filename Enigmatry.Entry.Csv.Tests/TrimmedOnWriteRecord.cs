namespace Enigmatry.Entry.Csv.Tests;

internal sealed class TrimmedOnWriteRecord
{
    [TrimmedOnWrite]
    public string? Text { get; init; }
}
