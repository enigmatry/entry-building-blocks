using CsvHelper.Configuration.Attributes;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class ValueObjectRecord
{
    [TypeConverter(typeof(EmailConverter))]
    public Email? Email { get; init; }

    [TypeConverter(typeof(MoneyConverter))]
    public Money? Price { get; init; }
}
