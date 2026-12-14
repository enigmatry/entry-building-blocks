using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;

namespace Enigmatry.Entry.Csv;

// The collection converters of CsvHelper write each item through the row and return null, so the items are escaped here.
internal sealed class FormulaEscapingWriterRow(IWriterRow row, FormulaInjectionEscaping escaping, bool itemsAreText) : IWriterRow
{
    public string?[]? HeaderRecord => row.HeaderRecord;
    public int Row => row.Row;
    public int Index => row.Index;
    public CsvContext Context => row.Context;
    public IWriterConfiguration Configuration => row.Configuration;

    public void WriteField(string? field) => row.WriteField(itemsAreText ? escaping.Escape(field, field) : field);

    public void WriteField<T>(T? field) => row.WriteField(EscapeText(field));

    public void WriteField<T>(T? field, ITypeConverter converter) => row.WriteField(EscapeText(field), converter);

    public void WriteField<T, TConverter>(T? field) => row.WriteField<T?, TConverter>(EscapeText(field));

    public void WriteField(string? field, bool shouldQuote) => row.WriteField(field, shouldQuote);

    public void WriteConvertedField(string? field, Type fieldType) => row.WriteConvertedField(field, fieldType);

    public void WriteComment(string? comment) => row.WriteComment(comment);

    public void WriteHeader<T>() => row.WriteHeader<T>();

    public void WriteHeader(Type type) => row.WriteHeader(type);

    public void WriteRecord<T>(T record) => row.WriteRecord(record);

    private T? EscapeText<T>(T? field) =>
        field is string text ? (T?)(object?)escaping.Escape(text, text) : field;
}
