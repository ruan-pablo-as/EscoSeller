import { describe, expect, it } from 'vitest'
import { withoutTrailingSlash } from './url'

describe('withoutTrailingSlash', () => {
  it('removes one or more slashes at the end', () => {
    expect(withoutTrailingSlash('https://api.example.com/')).toBe('https://api.example.com')
    expect(withoutTrailingSlash('https://api.example.com//')).toBe('https://api.example.com')
  })

  it('keeps URLs that do not end with a slash', () => {
    expect(withoutTrailingSlash('https://api.example.com/v1')).toBe('https://api.example.com/v1')
  })
})
