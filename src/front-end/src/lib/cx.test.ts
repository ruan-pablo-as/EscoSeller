import { describe, expect, it } from 'vitest'
import { cx } from './cx'

describe('cx', () => {
  it('joins class names with a single space', () => {
    expect(cx('card', 'shadow-stamp')).toBe('card shadow-stamp')
  })

  it('skips false, null, undefined and empty values', () => {
    const isSelected = false

    expect(cx('card', isSelected && 'selected', null, undefined, '')).toBe('card')
  })
})
