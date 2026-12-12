import { describe, expect, it } from 'vitest'
import { normalizePhone } from './phone'

describe('normalizePhone', () => {
  it.each([
    ['(41) 99999-8888', '5541999998888'],
    ['41 3000-0000', '554130000000'],
    ['+55 41 99999-8888', '5541999998888'],
    ['(041) 99999-8888', '5541999998888'],
    ['041 3000-0000', '554130000000'],
    ['0055 41 99999-8888', '5541999998888'],
  ])('keeps the digits of "%s" with the country code', (typedPhone, storedPhone) => {
    expect(normalizePhone(typedPhone)).toBe(storedPhone)
  })

  it.each(['', '99999-8888', '12345678901234', '+44 1234 567890'])(
    'rejects "%s", which has no area code, too many digits or another country code',
    (typedPhone) => {
      expect(normalizePhone(typedPhone)).toBeNull()
    },
  )
})
