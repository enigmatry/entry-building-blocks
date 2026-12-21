using CsvHelper.Configuration.Attributes;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class ConstantRecord
{
    public string? Name { get; init; }

    [Constant(-3)]
    public int Count { get; init; }

    [Constant("=1+1")]
    public string? Formula { get; init; }
}
