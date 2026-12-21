using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class ItemRecordListConverter : DefaultTypeConverter
{
    public override string? ConvertToString(object? value, IWriterRow row, MemberMapData memberMapData)
    {
        foreach (var item in (List<NumberRecord>)value!)
        {
            row.WriteRecord(item);
        }

        return null;
    }
}
