using CsvHelper.Configuration.Attributes;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class UnquotedTextRecord
{
    [TypeConverter(typeof(UnquotedFieldConverter))]
    public string? Value { get; init; }
}
