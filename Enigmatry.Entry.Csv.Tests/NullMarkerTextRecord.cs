using CsvHelper.Configuration.Attributes;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class NullMarkerTextRecord
{
    [NullValues("-")]
    public string? Value { get; init; }
}
