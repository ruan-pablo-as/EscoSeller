import { useId } from 'react'
import { Button, SkeletonList } from '../../components/ui'
import { cx } from '../../lib/cx'
import { formatDateTime, formatSignedQuantity } from '../../lib/format'
import type { StockMovementEntry } from './adminProducts'
import { LoadError } from './LoadError'
import { stockMovementReasonLabels } from './productLabels'
import { useStockMovements } from './useStockMovements'

export interface StockHistoryProps {
  productId: string
}

/** ADM-04: every change in the stock of the product, newest first (RN-23). */
export function StockHistory({ productId }: StockHistoryProps) {
  const history = useStockMovements(productId)
  const headingId = useId()

  function renderContent() {
    if (!history.data) {
      return history.isError ? (
        <LoadError onRetry={() => history.refetch()}>Não foi possível carregar o histórico.</LoadError>
      ) : (
        <SkeletonList label="Carregando o histórico…" rows={2} />
      )
    }

    const entries = history.data.pages.flatMap((page) => page.items)
    if (entries.length === 0) {
      return <p className="m-0 text-text-muted">Nenhuma movimentação ainda.</p>
    }

    return (
      <>
        <ol className="m-0 flex list-none flex-col p-0">
          {entries.map((entry) => (
            <StockHistoryLine key={entry.id} entry={entry} />
          ))}
        </ol>
        {history.hasNextPage && (
          <Button
            variant="secondary"
            size="sm"
            onPress={() => history.fetchNextPage()}
            isPending={history.isFetchingNextPage}
            className="self-start"
          >
            Mostrar mais
          </Button>
        )}
      </>
    )
  }

  return (
    <section aria-labelledby={headingId} className="flex flex-col gap-3">
      <h3 id={headingId} className="m-0 text-base font-extrabold">
        Histórico do estoque
      </h3>
      {renderContent()}
    </section>
  )
}

function StockHistoryLine({ entry }: { entry: StockMovementEntry }) {
  const addsToStock = entry.quantityChange > 0

  return (
    <li className="flex items-start justify-between gap-3 border-b-2 border-border-subtle py-3 last:border-b-0">
      <div className="flex min-w-0 flex-col">
        <span className="font-extrabold">{stockMovementReasonLabels[entry.reason]}</span>
        <span className="text-sm text-text-muted">{formatDateTime(entry.createdAt)}</span>
        {entry.notes && <span className="text-sm break-words">{entry.notes}</span>}
      </div>
      <span className={cx('shrink-0 text-lg font-extrabold', addsToStock ? 'text-success' : 'text-danger')}>
        {formatSignedQuantity(entry.quantityChange)}
      </span>
    </li>
  )
}
