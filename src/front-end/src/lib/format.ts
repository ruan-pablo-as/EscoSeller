const moneyFormatter = new Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' })

/** "R$ 1.234,56". Money arrives from the API as a decimal number. */
export function formatMoney(value: number): string {
  return moneyFormatter.format(value)
}

/** A date without time from the API ("2026-11-24") shown as "24/11/2026". */
export function formatDateOnly(isoDate: string): string {
  const [year, month, day] = isoDate.split('-')
  return `${day}/${month}/${year}`
}

/** A stored phone ("5541999998888") shown as "(41) 99999-8888". Other formats are shown as they are. */
export function formatPhone(storedPhone: string): string {
  const match = /^55(\d{2})(\d{4,5})(\d{4})$/.exec(storedPhone)
  if (!match) {
    return storedPhone
  }

  const [, areaCode, firstPart, lastPart] = match
  return `(${areaCode}) ${firstPart}-${lastPart}`
}
