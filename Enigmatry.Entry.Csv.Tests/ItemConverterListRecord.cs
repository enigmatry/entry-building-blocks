using CsvHelper.Configuration.Attributes;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class ItemConverterListRecord
{
    [TypeConverter(typeof(ItemConverterListConverter))]
    public List<string>? Items { get; init; }

    public string? Next { get; init; }
}
