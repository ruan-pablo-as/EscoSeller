import { formatUnits } from '../../lib/format'
import type { ProductDetails } from './adminProducts'
import { StockHistory } from './StockHistory'
import { StockRecountForm } from './StockRecountForm'

export interface StockPanelProps {
  product: ProductDetails
}

/** ADM-04: the stock now, the recount and the history. A made-to-order product does not use stock (RN-21). */
export function StockPanel({ product }: StockPanelProps) {
  return (
    <div className="flex flex-col gap-6">
      {product.isMadeToOrder ? (
        <MadeToOrderNote stockQuantity={product.stockQuantity} />
      ) : (
        <>
          <p className="m-0 text-lg">
            Estoque atual: <strong>{formatUnits(product.stockQuantity)}</strong>
          </p>
          <StockRecountForm productId={product.id} stockQuantity={product.stockQuantity} />
        </>
      )}
      <StockHistory productId={product.id} />
    </div>
  )
}

function MadeToOrderNote({ stockQuantity }: { stockQuantity: number }) {
  return (
    <div className="flex flex-col gap-1">
      <p className="m-0">Sob encomenda: vende sem estoque, então não recebe produção nem correção.</p>
      {stockQuantity > 0 && (
        <p className="m-0 text-text-muted">
          Estoque guardado: {formatUnits(stockQuantity)}. Ele volta a valer se você desmarcar "Sob encomenda".
        </p>
      )}
    </div>
  )
}
