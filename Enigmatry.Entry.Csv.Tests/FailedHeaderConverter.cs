using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;

namespace Enigmatry.Entry.Csv.Tests;

internal sealed class FailedHeaderConverter : DefaultTypeConverter
{
    public override string? ConvertToString(object? value, IWriterRow row, MemberMapData memberMapData)
    {
        try
        {
            row.WriteHeader<List<string>>();
        }
        catch (ConfigurationException)
        {
        }

        row.WriteField("=1+1");
        row.WriteField("=2+2");

        return null;
    }
}
