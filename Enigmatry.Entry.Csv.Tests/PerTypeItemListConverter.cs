using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class PerTypeItemListConverter : DefaultTypeConverter
{
    public override string? ConvertToString(object? value, IWriterRow row, MemberMapData memberMapData)
    {
        foreach (var item in (List<object>)value!)
        {
            if (item is string text)
            {
                row.WriteField(text);
            }
            else
            {
                row.WriteField(item);
            }
        }

        return null;
    }
}
