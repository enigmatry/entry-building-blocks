using CsvHelper.Configuration.Attributes;

namespace Enigmatry.Entry.Csv.Tests;

public class ConvertedTextRecord
{
    [TypeConverter(typeof(TrimmingStringConverter))]
    public string? Value { get; init; }
}
