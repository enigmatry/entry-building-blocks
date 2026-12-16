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

        // CsvHelper's own collection converters only enumerate the value, so they can enumerate it through the recorder.
        if (inner is IEnumerableConverter && inner.GetType().Assembly == typeof(IEnumerableConverter).Assembly)
        {
            var recorded = new CurrentItemEnumerable(items);
            return inner.ConvertToString(recorded,
                new FormulaEscapingWriterRow(row, escaping, () => recorded.Current is string), memberMapData);
        }

        var itemsAreText = value is IEnumerable<string>;
        return inner.ConvertToString(value, new FormulaEscapingWriterRow(row, escaping, () => itemsAreText), memberMapData);
    }
}
