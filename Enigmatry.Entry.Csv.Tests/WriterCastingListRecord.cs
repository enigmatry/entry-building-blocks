using CsvHelper.Configuration.Attributes;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class WriterCastingListRecord
{
    [TypeConverter(typeof(WriterCastingListConverter))]
    public List<string>? Items { get; init; }
}
