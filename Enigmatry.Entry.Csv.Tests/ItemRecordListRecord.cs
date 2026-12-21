using CsvHelper.Configuration.Attributes;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class ItemRecordListRecord
{
    [TypeConverter(typeof(ItemRecordListConverter))]
    public List<NumberRecord>? Items { get; init; }
}
