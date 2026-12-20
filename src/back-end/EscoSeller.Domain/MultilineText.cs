namespace EscoSeller.Domain;

/// <summary>Typed texts that may have several lines. In a text of a single line no control character is accepted.</summary>
public static class MultilineText
{
    /// <summary>
    /// Control characters other than line breaks and tabs. They are invisible, break PDFs and e-mails, and the database
    /// refuses one of them (the null character).
    /// </summary>
    public static bool HasInvalidCharacters(string text) =>
        text.Any(character => char.IsControl(character) && !IsLineBreakOrTab(character));

    private static bool IsLineBreakOrTab(char character) => character is '\n' or '\r' or '\t';
}
