using CsvHelper.Configuration.Attributes;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class DescriptionRecord
{
    [TypeConverter(typeof(DescriptionConverter))]
    public Dictionary<string, string>? Values { get; init; }
}
