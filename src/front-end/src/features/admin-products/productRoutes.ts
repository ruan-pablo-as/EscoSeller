/** The pages of the catalog in the owner panel. */
export const ADMIN_PRODUCTS_ROUTE = '/admin/products'
export const NEW_PRODUCT_ROUTE = '/admin/products/new'
export const PRODUCTION_ROUTE = '/admin/products/production'

export function productRoute(productId: string): string {
  return `${ADMIN_PRODUCTS_ROUTE}/${encodeURIComponent(productId)}`
}
