namespace EscoSeller.Domain;

/// <summary>Typed texts that may have several lines, such as the description of a product.</summary>
public static class MultilineText
{
    /// <summary>
    /// Control characters other than line breaks and tabs: they are invisible, break PDFs and e-mails, and the database
    /// refuses one of them (the null character). Direction marks too, as in <see cref="SingleLineText"/>.
    /// </summary>
    public static bool HasInvalidCharacters(string text) =>
        text.Any(character => (char.IsControl(character) && !IsLineBreakOrTab(character)) || DirectionMarks.Includes(character));

    private static bool IsLineBreakOrTab(char character) => character is '\n' or '\r' or '\t';
}
