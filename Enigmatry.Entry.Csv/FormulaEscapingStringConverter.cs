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
        field is { Length: > 1 } && field[0] == EscapeCharacter && IsFormula(field[1]);

    private static bool IsFormula(string? text) => !string.IsNullOrEmpty(text) && IsFormula(text[0]);

    private static bool IsFormula(char character) => FormulaCharacters.Contains(character);
}
