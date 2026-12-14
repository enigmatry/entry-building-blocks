namespace Enigmatry.Entry.Csv.Tests;

public class NestedTextRecord
{
    [Ignore] public TextRecord Inner { get; init; } = new();
}
