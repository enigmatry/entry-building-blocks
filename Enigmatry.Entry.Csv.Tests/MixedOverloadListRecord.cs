using CsvHelper.Configuration.Attributes;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class MixedOverloadListRecord
{
    [TypeConverter(typeof(MixedOverloadListConverter))]
    public List<object>? Items { get; init; }

    public string? Next { get; init; }
}
