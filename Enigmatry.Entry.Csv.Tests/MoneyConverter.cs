using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class MoneyConverter : DefaultTypeConverter
{
    public override string? ConvertToString(object? value, IWriterRow row, MemberMapData memberMapData) =>
        ((Money)value!).Amount.ToString("0.00", row.Configuration.CultureInfo);
}
