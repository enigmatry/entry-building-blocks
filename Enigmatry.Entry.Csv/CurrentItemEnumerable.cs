using System.Collections;

namespace Enigmatry.Entry.Csv;

internal sealed class CurrentItemEnumerable(IEnumerable items) : IEnumerable
{
    public object? Current { get; private set; }

    public IEnumerator GetEnumerator()
    {
        foreach (var item in items)
        {
            Current = item;
            yield return item;
        }
    }
}
