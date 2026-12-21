import { CardLink } from '../../components/ui'
import { formatMoney, formatUnits } from '../../lib/format'
import type { ProductSummary } from './adminProducts'
import { ProductBadges } from './ProductBadges'
import { productRoute } from './productRoutes'

export interface ProductListItemProps {
  product: ProductSummary
}

/** A product in the owner's list; the whole card opens its page. */
export function ProductListItem({ product }: ProductListItemProps) {
  const details = [product.code, formatMoney(product.unitPrice)]
  if (!product.isMadeToOrder) {
    details.push(`estoque: ${formatUnits(product.stockQuantity)}`)
  }

  return (
    <CardLink href={productRoute(product.id)} className="flex flex-wrap items-center justify-between gap-3">
      <span className="flex min-w-0 items-center gap-3">
        {product.coverImageUrl ? (
          <img src={product.coverImageUrl} alt="" className="size-14 shrink-0 rounded-md border border-border object-cover" />
        ) : (
          <span className="flex size-14 shrink-0 items-center justify-center rounded-md border border-dashed border-border text-center text-xs text-text-muted">
            Sem foto
          </span>
        )}
        <span className="flex min-w-0 flex-col">
          <span className="text-lg font-extrabold">{product.name}</span>
          <span className="text-sm text-text-muted">{details.join(' · ')}</span>
        </span>
      </span>
      <ProductBadges product={product} />
    </CardLink>
  )
}
