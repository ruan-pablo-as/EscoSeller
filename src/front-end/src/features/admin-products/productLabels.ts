import type { BadgeTone } from '../../components/ui'
import type { ProductStatus, StockMovementReason } from './adminProducts'

/** How the owner panel names each status (RN-01). */
export const productStatusLabels: Record<ProductStatus, string> = {
  draft: 'Rascunho',
  active: 'À venda',
  inactive: 'Pausado',
  discontinued: 'Descontinuado',
}

export const productStatusTones: Record<ProductStatus, BadgeTone> = {
  draft: 'neutral',
  active: 'success',
  inactive: 'warning',
  discontinued: 'neutral',
}

export const stockMovementReasonLabels: Record<StockMovementReason, string> = {
  production: 'Produção',
  sale: 'Venda',
  cancellation: 'Cancelamento',
  adjustment: 'Correção',
}
