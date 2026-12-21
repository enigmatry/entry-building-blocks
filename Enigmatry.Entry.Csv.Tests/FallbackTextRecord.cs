using CsvHelper.Configuration.Attributes;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class FallbackTextRecord
{
    [TypeConverter(typeof(ReturnedFallbackConverter))]
    public string? Value { get; init; }
}
