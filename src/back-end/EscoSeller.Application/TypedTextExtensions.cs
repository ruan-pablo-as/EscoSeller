namespace EscoSeller.Application;

internal static class TypedTextExtensions
{
    /// <summary>The text as the Domain keeps it, so the validators and the Domain apply the same limits.</summary>
    public static string TrimOrEmpty(this string? text) => text?.Trim() ?? string.Empty;
}
