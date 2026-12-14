using CsvHelper;
using CsvHelper.Configuration;

namespace Enigmatry.Entry.Csv;

internal sealed class FormulaInjectionEscaping
{
    private const char EscapeCharacter = '\'';
    private static readonly char[] FormulaCharacters = ['=', '+', '-', '@', '\t', '\r'];

    private bool _fieldEscaped;

    public void Apply(ClassMap classMap)
    {
        foreach (var memberMap in classMap.MemberMaps)
        {
            if (memberMap.Data.TypeConverter is { } converter)
            {
                memberMap.Data.TypeConverter = new FormulaEscapingConverter(converter, this);
            }
        }

        foreach (var referenceMap in classMap.ReferenceMaps)
        {
            Apply(referenceMap.Data.Mapping);
        }
    }

    public string? Escape(object? value, string? text)
    {
        if (value is not string || text is not [var first, ..] || !FormulaCharacters.Contains(first))
        {
            return text;
        }

        _fieldEscaped = true;
        return EscapeCharacter + text;
    }

    // CsvWriter asks whether to quote a field right after converting it, so the flag belongs to that field.
    public bool ShouldQuote(ShouldQuoteArgs args)
    {
        var fieldEscaped = _fieldEscaped;
        _fieldEscaped = false;
        return fieldEscaped || ConfigurationFunctions.ShouldQuote(args);
    }
}
