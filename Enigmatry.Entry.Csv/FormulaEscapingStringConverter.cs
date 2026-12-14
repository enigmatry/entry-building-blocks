using CsvHelper;
using CsvHelper.Configuration;
using CsvHelper.TypeConversion;

namespace Enigmatry.Entry.Csv;

internal class FormulaEscapingStringConverter : StringConverter
{
    private const char EscapeCharacter = '\'';
    private static readonly char[] FormulaCharacters = ['=', '+', '-', '@', '\t', '\r'];

    public override string? ConvertToString(object? value, IWriterRow row, MemberMapData memberMapData)
    {
        var text = base.ConvertToString(value, row, memberMapData);
        return IsFormula(text) ? EscapeCharacter + text : text;
    }

    public static bool IsEscaped(string? field) =>
        field is [EscapeCharacter, var second, ..] && FormulaCharacters.Contains(second);

    private static bool IsFormula(string? text) => text is [var first, ..] && FormulaCharacters.Contains(first);
}
