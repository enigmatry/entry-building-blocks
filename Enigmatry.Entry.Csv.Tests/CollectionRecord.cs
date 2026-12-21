namespace Enigmatry.Entry.Csv.Tests;

internal sealed class CollectionRecord<T>
{
    public string? Name { get; init; }
    public T? Items { get; init; }
}
