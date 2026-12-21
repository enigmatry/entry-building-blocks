using CsvHelper.Configuration.Attributes;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class PerTypeItemListRecord
{
    [TypeConverter(typeof(PerTypeItemListConverter))]
    public List<object>? Items { get; init; }
}
