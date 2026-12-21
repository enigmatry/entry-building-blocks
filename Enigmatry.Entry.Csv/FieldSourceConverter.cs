using System.Collections;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;

namespace Enigmatry.Entry.Csv;

internal sealed class FieldSourceConverter(ITypeConverter inner, FormulaEscapingCsvWriter writer) : ITypeConverter
{
    public object? ConvertFromString(string? text, IReaderRow row, MemberMapData memberMapData) =>
        inner.ConvertFromString(text, row, memberMapData);

    public string? ConvertToString(object? value, IWriterRow row, MemberMapData memberMapData)
    {
        if (value is not string and IEnumerable items && WritesItemsAsText(inner))
        {
            var recorded = new CurrentItemEnumerable(items);
            writer.SetSource(recorded);
            return inner.ConvertToString(recorded, row, memberMapData);
        }

        writer.SetSource(value);
        return inner.ConvertToString(value, row, memberMapData);
    }

    // IEnumerableConverter writes each item as text and only enumerates the value, so it can enumerate it through the recorder.
    private static bool WritesItemsAsText(ITypeConverter converter) =>
        converter.GetType().GetMethod(nameof(ITypeConverter.ConvertToString),
            [typeof(object), typeof(IWriterRow), typeof(MemberMapData)])?.DeclaringType == typeof(IEnumerableConverter);
}
