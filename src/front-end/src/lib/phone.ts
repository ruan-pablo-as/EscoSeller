const BRAZIL_COUNTRY_CODE = '55'

/**
 * Same rule as the API and the sign-up trigger (docs/04): digits only, with the country code 55.
 * Returns null when the phone has no area code, has too many digits or is from another country.
 */
export function normalizePhone(typedPhone: string): string | null {
  // Zeros at the start are dialing prefixes ("041...", "0055..."), not part of the number.
  const digits = typedPhone.replace(/\D/g, '').replace(/^0+/, '')

  const hasAreaCodeButNoCountryCode = digits.length === 10 || digits.length === 11
  if (hasAreaCodeButNoCountryCode) {
    return BRAZIL_COUNTRY_CODE + digits
  }

  const hasBrazilianCountryCode = (digits.length === 12 || digits.length === 13) && digits.startsWith(BRAZIL_COUNTRY_CODE)
  return hasBrazilianCountryCode ? digits : null
}
