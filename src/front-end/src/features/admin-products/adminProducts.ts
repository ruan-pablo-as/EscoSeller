/** Product status (RN-01). */
export type ProductStatus = 'draft' | 'active' | 'inactive' | 'discontinued'

/** A line of GET /api/admin/products, which lists every product by name. */
export interface ProductSummary {
  id: string
  /** EC001, EC002... (RN-20). */
  code: string
  name: string
  unitPrice: number
  stockQuantity: number
  isMadeToOrder: boolean
  status: ProductStatus
  /** "Esgotado" (RN-02). */
  isSoldOut: boolean
  coverImageUrl: string | null
}

export interface ProductImage {
  id: string
  url: string
}

/** GET /api/admin/products/{id}, which is also the answer of every change to the product. */
export interface ProductDetails extends ProductSummary {
  description: string | null
  /**
   * The version of the data on the screen. It goes back to the API exactly as it came (never through Date, which
   * drops the microseconds), so the API refuses a save from a page that is out of date (D-82).
   */
  updatedAt: string
  /** False after the first sale: then removing discontinues instead of deleting (RN-03). */
  canBeDeleted: boolean
  images: ProductImage[]
}

/** What the owner types about a product (ADM-01). */
export interface ProductData {
  name: string
  description: string
  unitPrice: number
  isMadeToOrder: boolean
}

export interface UpdateProductRequest extends ProductData {
  expectedUpdatedAt: string
}

export interface ChangeProductStatusRequest {
  status: ProductStatus
  expectedUpdatedAt: string
}

/** The answer of DELETE /api/admin/products/{id} (RN-03). */
export interface ProductRemoval {
  outcome: 'deleted' | 'discontinued'
}

export type StockMovementReason = 'production' | 'sale' | 'cancellation' | 'adjustment'

/** A line of the stock history of a product (ADM-04). */
export interface StockMovementEntry {
  id: string
  /** With sign: +24 for a production, -2 for a recount that found two units less. */
  quantityChange: number
  reason: StockMovementReason
  notes: string | null
  createdAt: string
}

export interface StockMovementPage {
  items: StockMovementEntry[]
  totalCount: number
}

/**
 * The owner says how many units there are now; the API saves the difference to the current stock (RN-23). It refuses
 * the count when the stock is no longer the one the page showed, instead of undoing a sale or a production (D-83).
 */
export interface StockRecountRequest {
  countedQuantity: number
  expectedStockQuantity: number
  notes: string
}

export interface ReorderProductImagesRequest {
  imageIds: string[]
}

/** The weekly production of several products at once, saved all or nothing (D-81). */
export interface ProductionRequest {
  items: { productId: string; quantity: number }[]
}

export const ADMIN_PRODUCTS_PATH = '/api/admin/products'
export const PRODUCTION_PATH = '/api/admin/stock/production'
export const MAX_PRODUCT_IMAGES = 6
export const MAX_IMAGE_BYTES = 5 * 1024 * 1024
export const ACCEPTED_IMAGE_TYPES = ['image/jpeg', 'image/png', 'image/webp']

export function productPath(productId: string): string {
  return `${ADMIN_PRODUCTS_PATH}/${encodeURIComponent(productId)}`
}

/**
 * The keys of the cached answers. Everything starts with "admin-products", so a change in the stock can refresh the
 * list, the product and its history at once.
 */
export const adminProductKeys = {
  all: ['admin-products'] as const,
  list: () => [...adminProductKeys.all, 'list'] as const,
  details: (productId: string) => [...adminProductKeys.all, 'details', productId] as const,
  stockMovements: (productId: string) => [...adminProductKeys.all, 'stock-movements', productId] as const,
}
