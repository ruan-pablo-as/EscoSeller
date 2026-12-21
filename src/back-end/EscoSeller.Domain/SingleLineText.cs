using System.Globalization;

namespace EscoSeller.Domain;

/// <summary>Typed texts of a single line, such as names and notes.</summary>
public static class SingleLineText
{
    /// <summary>
    /// Characters that are invisible or break the line (control characters and the Unicode line breaks), and direction
    /// marks, which show the rest of the text backwards and could disguise a name (docs/07).
    /// </summary>
    public static bool HasInvalidCharacters(string text) =>
        text.Any(character => char.IsControl(character) || IsUnicodeLineBreak(character) || DirectionMarks.Includes(character));

    private static bool IsUnicodeLineBreak(char character) =>
        char.GetUnicodeCategory(character) is UnicodeCategory.LineSeparator or UnicodeCategory.ParagraphSeparator;
}
