import { describe, expect, it } from 'vitest'
import { formatDateOnly, formatMoney, formatPhone } from './format'

const NON_BREAKING_SPACE = ' '

describe('formatMoney', () => {
  it('formats in Brazilian reais, with a non-breaking space after "R$"', () => {
    expect(formatMoney(1234.56)).toBe(`R$${NON_BREAKING_SPACE}1.234,56`)
    expect(formatMoney(3)).toBe(`R$${NON_BREAKING_SPACE}3,00`)
  })
})

describe('formatDateOnly', () => {
  it('shows the date as day/month/year', () => {
    expect(formatDateOnly('2026-11-24')).toBe('24/11/2026')
    expect(formatDateOnly('2026-01-01')).toBe('01/01/2026')
  })
})

describe('formatPhone', () => {
  it.each([
    ['5541999998888', '(41) 99999-8888'],
    ['554130000000', '(41) 3000-0000'],
    ['4412345678901', '4412345678901'],
  ])('shows %s as %s', (storedPhone, shownPhone) => {
    expect(formatPhone(storedPhone)).toBe(shownPhone)
  })
})
