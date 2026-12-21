using CsvHelper.Configuration.Attributes;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class StringListWriteFieldRecord
{
    [TypeConverter(typeof(StringListWriteFieldConverter))]
    public List<string>? Items { get; init; }

    public string? Next { get; init; }
}
