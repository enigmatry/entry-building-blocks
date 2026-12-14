using System.Collections;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;

namespace Enigmatry.Entry.Csv;

// The collection converters of CsvHelper write each item through the row and return null, so the items are escaped here.
internal sealed class FormulaEscapingWriterRow(IWriterRow row, FormulaInjectionEscaping escaping, IEnumerator items) : IWriterRow
{
    public string?[]? HeaderRecord => row.HeaderRecord;
    public int Row => row.Row;
    public int Index => row.Index;
    public CsvContext Context => row.Context;
    public IWriterConfiguration Configuration => row.Configuration;

    // Collection converters write the items in order, so the current item tells whether the field is text.
    public void WriteField(string? field) => row.WriteField(escaping.Escape(items.MoveNext() ? items.Current : null, field));

    public void WriteField<T>(T? field) => WriteField(field, row.Context.TypeConverterCache.GetConverter(field?.GetType() ?? typeof(string)));

    public void WriteField<T>(T? field, ITypeConverter converter) => row.WriteField(field, new FormulaEscapingConverter(converter, escaping));

    public void WriteField<T, TConverter>(T? field) => WriteField(field, row.Context.TypeConverterCache.GetConverter<TConverter>());

    public void WriteField(string? field, bool shouldQuote) => row.WriteField(field, shouldQuote);

    public void WriteConvertedField(string? field, Type fieldType) => row.WriteConvertedField(field, fieldType);

    public void WriteComment(string? comment) => row.WriteComment(comment);

    public void WriteHeader<T>() => row.WriteHeader<T>();

    public void WriteHeader(Type type) => row.WriteHeader(type);

    public void WriteRecord<T>(T record) => row.WriteRecord(record);
}
