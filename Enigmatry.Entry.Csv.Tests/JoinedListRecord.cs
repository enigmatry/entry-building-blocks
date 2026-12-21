using CsvHelper.Configuration.Attributes;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class JoinedListRecord<T>
{
    [TypeConverter(typeof(JoiningListConverter))]
    public List<T>? Items { get; init; }
}
