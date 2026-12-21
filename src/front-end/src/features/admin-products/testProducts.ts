import type { ProductDetails, ProductImage, ProductSummary } from './adminProducts'

/** Fictitious products for the tests and stories (no real data, docs/07). */
export const VERSION_1 = '2026-12-20T15:30:00.123456+00:00'
export const VERSION_2 = '2026-12-20T15:45:10.654321+00:00'

function fakePhoto(id: string, color: string): ProductImage {
  const svg = `<svg xmlns="http://www.w3.org/2000/svg" width="80" height="60"><rect width="80" height="60" fill="${color}"/></svg>`
  return { id, url: `data:image/svg+xml,${encodeURIComponent(svg)}` }
}

export const redVelvetPhotos: ProductImage[] = [
  fakePhoto('a1b2c3d4-0000-4000-8000-000000000001', 'firebrick'),
  fakePhoto('a1b2c3d4-0000-4000-8000-000000000002', 'peachpuff'),
  fakePhoto('a1b2c3d4-0000-4000-8000-000000000003', 'sienna'),
]

export const redVelvet: ProductDetails = {
  id: '0f1e2d3c-0000-4000-8000-000000000001',
  code: 'EC001',
  name: 'Cookie Red Velvet',
  description: 'Massa vermelha com gotas de chocolate branco',
  unitPrice: 12.5,
  stockQuantity: 24,
  isMadeToOrder: false,
  status: 'active',
  isSoldOut: false,
  updatedAt: VERSION_1,
  canBeDeleted: true,
  coverImageUrl: redVelvetPhotos[0].url,
  images: redVelvetPhotos,
}

export const nutellaBrownie: ProductDetails = {
  ...redVelvet,
  id: '0f1e2d3c-0000-4000-8000-000000000002',
  code: 'EC002',
  name: 'Brownie de Nutella',
  description: null,
  unitPrice: 9,
  stockQuantity: 0,
  status: 'draft',
  coverImageUrl: null,
  images: [],
}

export const potCake: ProductDetails = {
  ...redVelvet,
  id: '0f1e2d3c-0000-4000-8000-000000000003',
  code: 'EC003',
  name: 'Bolo de pote',
  stockQuantity: 0,
  isMadeToOrder: true,
}

export const pistachioCookie: ProductDetails = {
  ...redVelvet,
  id: '0f1e2d3c-0000-4000-8000-000000000004',
  code: 'EC004',
  name: 'Cookie de Pistache',
  stockQuantity: 3,
  status: 'discontinued',
  canBeDeleted: false,
}

export function summaryOf(product: ProductDetails): ProductSummary {
  const { id, code, name, unitPrice, stockQuantity, isMadeToOrder, status, isSoldOut, coverImageUrl } = product
  return { id, code, name, unitPrice, stockQuantity, isMadeToOrder, status, isSoldOut, coverImageUrl }
}
