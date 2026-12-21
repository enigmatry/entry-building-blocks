using CsvHelper.Configuration.Attributes;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class WrittenFallbackTextRecord
{
    [TypeConverter(typeof(WrittenFallbackConverter))]
    public string? Value { get; init; }
}
