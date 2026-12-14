using System.Collections;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;

namespace Enigmatry.Entry.Csv;

internal sealed class FormulaEscapingConverter(ITypeConverter inner, FormulaInjectionEscaping escaping) : ITypeConverter
{
    public object? ConvertFromString(string? text, IReaderRow row, MemberMapData memberMapData) =>
        inner.ConvertFromString(text, row, memberMapData);

    public string? ConvertToString(object? value, IWriterRow row, MemberMapData memberMapData) =>
        value is IEnumerable items and not string
            ? inner.ConvertToString(value, new FormulaEscapingWriterRow(row, escaping, items.GetEnumerator()), memberMapData)
            : escaping.Escape(value, inner.ConvertToString(value, row, memberMapData));
}
