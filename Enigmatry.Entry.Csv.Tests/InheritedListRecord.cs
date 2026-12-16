using CsvHelper.Configuration.Attributes;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class InheritedListRecord
{
    [TypeConverter(typeof(InheritedListConverter))]
    public List<object>? Items { get; init; }
}
