using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class ReturnedFallbackConverter : DefaultTypeConverter
{
    public override string? ConvertToString(object? value, IWriterRow row, MemberMapData memberMapData)
    {
        try
        {
            row.WriteField(1, new ThrowingConverter());
        }
        catch (InvalidOperationException)
        {
            return "=1+1";
        }

        return null;
    }
}
