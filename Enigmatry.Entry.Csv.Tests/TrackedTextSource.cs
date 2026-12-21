namespace Enigmatry.Entry.Csv.Tests;

internal sealed class TrackedTextSource
{
    public int Opened { get; private set; }
    public int Disposed { get; private set; }

    public IEnumerable<string> Iterate(params string[] items)
    {
        Opened++;
        try
        {
            foreach (var item in items)
            {
                yield return item;
            }
        }
        finally
        {
            Disposed++;
        }
    }
}
