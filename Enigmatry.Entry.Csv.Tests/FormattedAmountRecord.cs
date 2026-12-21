using CsvHelper.Configuration.Attributes;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class FormattedAmountRecord
{
    [TypeConverter(typeof(TwoDecimalsConverter))]
    public decimal Amount { get; init; }
}
