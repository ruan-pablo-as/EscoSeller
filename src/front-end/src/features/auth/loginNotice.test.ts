import { describe, expect, it } from 'vitest'
import { readLoginNotice, withLoginNotice } from './loginNotice'

describe('readLoginNotice', () => {
  it('turns a known notice into its message', () => {
    expect(readLoginNotice(withLoginNotice('password-changed'))).toBe('Senha alterada. Entre com a senha nova.')
  })

  it.each([null, undefined, {}, { notice: 'toString' }, { notice: 42 }, { from: '/shop' }])(
    'shows nothing for %j',
    (locationState) => {
      expect(readLoginNotice(locationState)).toBeNull()
    },
  )
})
