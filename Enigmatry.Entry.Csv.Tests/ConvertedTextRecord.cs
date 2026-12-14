using CsvHelper.Configuration.Attributes;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class ConvertedTextRecord
{
    [TypeConverter(typeof(TrimmingStringConverter))]
    public string? Value { get; init; }
}
