using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class MixedOverloadListConverter : DefaultTypeConverter
{
    public override string? ConvertToString(object? value, IWriterRow row, MemberMapData memberMapData)
    {
        foreach (var item in (List<object>)value!)
        {
            if (item is string label)
            {
                row.WriteField<object>(label);
            }
            else
            {
                row.WriteField(Convert.ToString(item, row.Configuration.CultureInfo));
            }
        }

        return null;
    }
}
