namespace EscoSeller.Domain;

/// <summary>
/// Invisible marks that change the direction of the text after them, as in Arabic and Hebrew. In a name or a note they
/// only serve to show the text backwards, so typed texts refuse them.
/// </summary>
internal static class DirectionMarks
{
    public static bool Includes(char character) =>
        character is '\u061C' or '\u200E' or '\u200F' or (>= '\u202A' and <= '\u202E') or (>= '\u2066' and <= '\u2069');
}
