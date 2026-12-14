namespace Enigmatry.Entry.Csv.Tests;

internal sealed class NestedTextRecord
{
    [Ignore] public TextRecord Inner { get; init; } = new();
}
