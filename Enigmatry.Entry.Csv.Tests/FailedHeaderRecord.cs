using CsvHelper.Configuration.Attributes;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class FailedHeaderRecord
{
    [TypeConverter(typeof(FailedHeaderConverter))]
    public string? Value { get; init; }
}
