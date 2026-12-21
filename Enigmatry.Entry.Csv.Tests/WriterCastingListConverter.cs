using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class WriterCastingListConverter : DefaultTypeConverter
{
    public override string? ConvertToString(object? value, IWriterRow row, MemberMapData memberMapData)
    {
        var writer = (IWriter)row;
        foreach (var item in (List<string>)value!)
        {
            writer.WriteField(item);
        }

        return null;
    }
}
