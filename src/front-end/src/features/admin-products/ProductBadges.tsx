import { Badge } from '../../components/ui'
import type { ProductSummary } from './adminProducts'
import { productStatusLabels, productStatusTones } from './productLabels'

export interface ProductBadgesProps {
  product: ProductSummary
}

/** The status of the product and, when they apply, "Esgotado" (RN-02) and "Sob encomenda" (RN-21). */
export function ProductBadges({ product }: ProductBadgesProps) {
  return (
    <span className="flex flex-wrap items-center gap-2">
      <Badge tone={productStatusTones[product.status]}>{productStatusLabels[product.status]}</Badge>
      {product.isSoldOut && <Badge tone="danger">Esgotado</Badge>}
      {product.isMadeToOrder && <Badge tone="accent">Sob encomenda</Badge>}
    </span>
  )
}
