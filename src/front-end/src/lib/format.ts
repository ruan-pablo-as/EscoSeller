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

const dateTimeFormatter = new Intl.DateTimeFormat('pt-BR', {
  timeZone: 'America/Sao_Paulo',
  day: '2-digit',
  month: '2-digit',
  year: 'numeric',
  hour: '2-digit',
  minute: '2-digit',
})

/** A moment from the API ("2026-12-20T15:30:00Z") shown in Brasília time: "20/12/2026, 12:30". */
export function formatDateTime(isoDateTime: string): string {
  return dateTimeFormatter.format(new Date(isoDateTime))
}

const quantityFormatter = new Intl.NumberFormat('pt-BR')

/** "1 unidade", "1.200 unidades". */
export function formatUnits(quantity: number): string {
  const unit = Math.abs(quantity) === 1 ? 'unidade' : 'unidades'
  return `${quantityFormatter.format(quantity)} ${unit}`
}

const signedQuantityFormatter = new Intl.NumberFormat('pt-BR', { signDisplay: 'exceptZero' })

/** A change in a quantity, always with its sign: "+24", "-2". */
export function formatSignedQuantity(change: number): string {
  return signedQuantityFormatter.format(change)
}
