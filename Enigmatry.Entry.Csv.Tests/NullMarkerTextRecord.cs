using CsvHelper.Configuration.Attributes;

namespace Enigmatry.Entry.Csv.Tests;

public class NullMarkerTextRecord
{
    [NullValues("-")]
    public string? Value { get; init; }
}
