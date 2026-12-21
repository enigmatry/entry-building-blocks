using CsvHelper.Configuration.Attributes;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class RowTrimmedTextRecord
{
    [TypeConverter(typeof(RowTrimmingStringConverter))]
    public string? Value { get; init; }

    public string? Next { get; init; }
}
