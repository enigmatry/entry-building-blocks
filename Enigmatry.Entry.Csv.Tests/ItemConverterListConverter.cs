using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class ItemConverterListConverter : DefaultTypeConverter
{
    public override string? ConvertToString(object? value, IWriterRow row, MemberMapData memberMapData)
    {
        foreach (var item in (List<string>)value!)
        {
            row.WriteField(item, new BracketingItemConverter());
        }

        return null;
    }
}
