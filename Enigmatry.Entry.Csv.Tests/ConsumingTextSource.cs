namespace Enigmatry.Entry.Csv.Tests;

internal static class ConsumingTextSource
{
    public static IEnumerable<string> Of(params string[] items) => Drain(new Queue<string>(items));

    private static IEnumerable<string> Drain(Queue<string> queue)
    {
        while (queue.Count > 0)
        {
            yield return queue.Dequeue();
        }
    }
}
