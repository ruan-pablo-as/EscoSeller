import { describe, expect, it } from 'vitest'
import { readReturnPath } from './returnPath'

describe('readReturnPath', () => {
  it('returns a page of this site', () => {
    expect(readReturnPath({ from: '/account' })).toBe('/account')
  })

  it.each([[null], [{}], [{ from: 'https://fake-site.example' }], [{ from: '//fake-site.example' }]])(
    'ignores %j, which is not a page of this site',
    (state) => {
      expect(readReturnPath(state)).toBeNull()
    },
  )
})
