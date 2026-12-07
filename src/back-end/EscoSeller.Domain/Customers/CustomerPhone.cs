namespace EscoSeller.Domain.Customers;

/// <summary>
/// Phones are kept as digits with the Brazilian country code (55), e.g. "5541999998888". The sign-up trigger and the
/// front-end apply the same rule to the phone typed on the site (docs/04).
/// </summary>
public static class CustomerPhone
{
    private const string BrazilCountryCode = "55";

    /// <summary>
    /// Returns the stored form of the phone, or null when it has no area code, has too many digits or is not Brazilian.
    /// </summary>
    public static string? Normalize(string? typedPhone)
    {
        if (typedPhone is null)
        {
            return null;
        }

        // Leading zeros are dialing prefixes, as in "(041) 99999-8888" or "0055 41 ...": not part of the number.
        var digits = string.Concat(typedPhone.Where(char.IsAsciiDigit)).TrimStart('0');
        var hasAreaCodeButNoCountryCode = digits.Length is 10 or 11;
        if (hasAreaCodeButNoCountryCode)
        {
            return BrazilCountryCode + digits;
        }

        var hasBrazilianCountryCode = digits.Length is 12 or 13 && digits.StartsWith(BrazilCountryCode, StringComparison.Ordinal);
        return hasBrazilianCountryCode ? digits : null;
    }
}
