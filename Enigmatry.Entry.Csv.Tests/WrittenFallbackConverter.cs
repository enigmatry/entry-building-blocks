using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class WrittenFallbackConverter : DefaultTypeConverter
{
    public override string? ConvertToString(object? value, IWriterRow row, MemberMapData memberMapData)
    {
        try
        {
            row.WriteField(1, new ThrowingConverter());
        }
        catch (InvalidOperationException)
        {
            row.WriteField("=1+1");
        }

        return null;
    }
}
