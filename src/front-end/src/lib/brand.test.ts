import { describe, expect, it } from 'vitest'
import { createBrand } from './brand'

describe('createBrand', () => {
  it('uses a generic name and the placeholder logo when not configured', () => {
    const brand = createBrand({})

    expect(brand.name).toBe('Minha Loja')
    expect(brand.asset('mascote.webp')).toBe('/placeholder-logo.svg')
  })

  it('builds asset URLs from the configured bucket, ignoring trailing slashes', () => {
    const brand = createBrand({ name: 'Loja X', assetsUrl: 'https://cdn.example.com/brand-assets/' })

    expect(brand.name).toBe('Loja X')
    expect(brand.asset('logo-circular.webp')).toBe('https://cdn.example.com/brand-assets/logo-circular.webp')
  })
})
