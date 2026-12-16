using System.Collections;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;

namespace Enigmatry.Entry.Csv;

internal sealed class FormulaEscapingConverter(ITypeConverter inner, FormulaInjectionEscaping escaping) : ITypeConverter
{
    public object? ConvertFromString(string? text, IReaderRow row, MemberMapData memberMapData) =>
        inner.ConvertFromString(text, row, memberMapData);

    public string? ConvertToString(object? value, IWriterRow row, MemberMapData memberMapData)
    {
        if (value is string || value is not IEnumerable items)
        {
            return escaping.Escape(value, inner.ConvertToString(value, row, memberMapData));
        }

        // A converter that runs IEnumerableConverter's own ConvertToString only enumerates the value, so it can enumerate it through the recorder.
        if (inner.GetType().GetMethod(nameof(ITypeConverter.ConvertToString),
                [typeof(object), typeof(IWriterRow), typeof(MemberMapData)])?.DeclaringType == typeof(IEnumerableConverter))
        {
            var recorded = new CurrentItemEnumerable(items);
            return inner.ConvertToString(recorded,
                new FormulaEscapingWriterRow(row, escaping, () => recorded.Current is string), memberMapData);
        }

        var itemsAreText = value is IEnumerable<string>;
        return inner.ConvertToString(value, new FormulaEscapingWriterRow(row, escaping, () => itemsAreText), memberMapData);
    }
}
