using System.Globalization;
using System.Numerics;
using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;

namespace Enigmatry.Entry.Csv;

// CsvHelper 33 writes every field through WriteField(string, bool); the calls leading up to it remember the value the field comes from.
internal sealed class FormulaEscapingCsvWriter(TextWriter writer, CultureInfo culture) : CsvWriter(writer, culture, leaveOpen: true)
{
    private const char EscapeCharacter = '\'';
    private static readonly char[] FormulaCharacters = ['=', '+', '-', '@', '\t', '\r'];

    private static readonly Type[] NonTextTypes =
    [
        typeof(decimal), typeof(Half), typeof(Int128), typeof(BigInteger),
        typeof(DateTime), typeof(DateTimeOffset), typeof(DateOnly), typeof(TimeOnly), typeof(TimeSpan), typeof(Guid)
    ];

    private static readonly object UnknownSource = new();

    private object? _source = UnknownSource;
    private Type? _fieldType;
    private bool _writingHeader;

    public void EscapeMembers(ClassMap classMap)
    {
        foreach (var memberMap in classMap.MemberMaps)
        {
            if (memberMap.Data.TypeConverter is { } converter)
            {
                memberMap.Data.TypeConverter = new FieldSourceConverter(converter, this);
            }
        }

        foreach (var referenceMap in classMap.ReferenceMaps)
        {
            EscapeMembers(referenceMap.Data.Mapping);
        }
    }

    public void SetSource(object? source) => _source = source;

    public override void WriteHeader(Type type)
    {
        _writingHeader = true;
        try
        {
            base.WriteHeader(type);
        }
        finally
        {
            _writingHeader = false;
        }
    }

    // A record written from a converter has fields of its own: they are classified by their declared type, not by the enclosing member's value.
    public override void WriteRecord<T>(T? record) where T : default
    {
        _source = UnknownSource;
        try
        {
            base.WriteRecord(record);
        }
        finally
        {
            _source = UnknownSource;
        }
    }

    public override void WriteField<T>(T? field, ITypeConverter converter) where T : default
    {
        try
        {
            base.WriteField(field, new FieldSourceConverter(converter, this));
        }
        finally
        {
            _source = UnknownSource;
        }
    }

    public override void WriteConvertedField(string? field, Type fieldType)
    {
        _fieldType = fieldType;
        base.WriteConvertedField(field, fieldType);
        _source = UnknownSource;
        _fieldType = null;
    }

    public override void WriteField(string? field, bool shouldQuote)
    {
        if (!_writingHeader && field is [var first, ..] && FormulaCharacters.Contains(first) && !SourceIsNonText())
        {
            base.WriteField(EscapeCharacter + field, true);
            return;
        }

        base.WriteField(field, shouldQuote);
    }

    private bool SourceIsNonText()
    {
        var source = _source is CurrentItemEnumerable recorded ? recorded.Current : _source;
        if (ReferenceEquals(source, UnknownSource))
        {
            return _fieldType != null && IsNonText(_fieldType);
        }

        return source == null || IsNonText(source.GetType());
    }

    private static bool IsNonText(Type type) => IsNonTextValue(type) || IsNonTextCollection(type);

    private static bool IsNonTextValue(Type type)
    {
        var valueType = Nullable.GetUnderlyingType(type) ?? type;
        return valueType.IsPrimitive || valueType.IsEnum || NonTextTypes.Contains(valueType);
    }

    // A sequence of characters (a string, a List<char>, a List<char?>) is text; a single char is not.
    private static bool IsNonTextCollection(Type type)
    {
        var itemTypes = type.GetInterfaces()
            .Append(type)
            .Where(candidate => candidate.IsGenericType && candidate.GetGenericTypeDefinition() == typeof(IEnumerable<>))
            .Select(enumerable => enumerable.GenericTypeArguments[0])
            .ToList();
        return itemTypes.Count > 0 && itemTypes.All(itemType => (Nullable.GetUnderlyingType(itemType) ?? itemType) != typeof(char) && IsNonTextValue(itemType));
    }
}
