import { type FormEvent, useState } from 'react'
import { Alert, type AlertTone, Button, ConfirmDialog, EmptyState, NumberField, SkeletonList } from '../../components/ui'
import { ApiError } from '../../lib/apiClient'
import { describeSaveError, isConnectionFailure } from '../../lib/apiErrors'
import { formatUnits } from '../../lib/format'
import type { ProductSummary } from './adminProducts'
import { LoadError } from './LoadError'
import { productStatusLabels } from './productLabels'
import { useAdminProducts } from './useAdminProducts'
import { useRegisterProduction } from './useRegisterProduction'

const MAX_QUANTITY = 10_000
const WHOLE_NUMBER = { maximumFractionDigits: 0 } as const

const CONNECTION_DROPPED =
  'Não deu para confirmar se a produção foi lançada. Confira o estoque de cada produto antes de lançar de novo: lançar duas vezes soma duas vezes.'
const COULD_NOT_LAUNCH = 'Não foi possível lançar agora. Tente de novo em instantes.'

interface ProductionLine {
  product: ProductSummary
  quantity: number
}

interface Feedback {
  tone: AlertTone
  message: string
}

/** Made-to-order products do not use stock (RN-21), and discontinued ones left the line. */
function canReceiveProduction(product: ProductSummary): boolean {
  return !product.isMadeToOrder && product.status !== 'discontinued'
}

function describeRow(product: ProductSummary): string {
  const stock = `Estoque atual: ${formatUnits(product.stockQuantity)}`
  return product.status === 'active' ? stock : `${productStatusLabels[product.status]} · ${stock}`
}

function totalOf(lines: ProductionLine[]): number {
  return lines.reduce((total, line) => total + line.quantity, 0)
}

/** The lines to launch, from the typed quantities: empty and zero ones are left out, too big ones become errors. */
function collectProductionLines(products: ProductSummary[], quantities: Record<string, number>) {
  const lines: ProductionLine[] = []
  const errorsByProductId: Record<string, string> = {}
  for (const product of products) {
    const quantity = quantities[product.id]
    const wasLeftEmpty = quantity === undefined || Number.isNaN(quantity) || quantity === 0
    if (wasLeftEmpty) {
      continue
    }
    if (quantity > MAX_QUANTITY) {
      errorsByProductId[product.id] = 'Use no máximo 10.000 unidades.'
    } else {
      lines.push({ product, quantity })
    }
  }
  return { lines, errorsByProductId }
}

/**
 * ADM-04: the production of the week, for every product on one screen (D-81). The owner checks a summary before it
 * goes into the stock, all or nothing.
 */
export function ProductionForm() {
  const products = useAdminProducts()
  const registerProduction = useRegisterProduction()
  const [quantities, setQuantities] = useState<Record<string, number>>({})
  const [quantityErrors, setQuantityErrors] = useState<Record<string, string>>({})
  const [linesToConfirm, setLinesToConfirm] = useState<ProductionLine[] | null>(null)
  const [feedback, setFeedback] = useState<Feedback | null>(null)

  if (!products.data) {
    return products.isError ? (
      <LoadError onRetry={() => products.refetch()}>Não foi possível carregar os produtos.</LoadError>
    ) : (
      <SkeletonList label="Carregando produtos…" />
    )
  }

  const candidates = products.data.filter(canReceiveProduction)
  if (candidates.length === 0) {
    return (
      <EmptyState title="Nenhum produto para produzir">
        Produtos sob encomenda e descontinuados não recebem produção.
      </EmptyState>
    )
  }

  // The stock is fetched again after each launch (useRegisterProduction). When that fails, the screen may be missing
  // a production that got in, and launching it again would add it twice.
  const isStockOutdated = products.isError || products.isPaused

  function review(event: FormEvent) {
    event.preventDefault()
    setFeedback(null)
    const { lines, errorsByProductId } = collectProductionLines(candidates, quantities)
    setQuantityErrors(errorsByProductId)
    if (Object.keys(errorsByProductId).length > 0) {
      return
    }
    if (lines.length === 0) {
      setFeedback({ tone: 'danger', message: 'Informe quanto você produziu de pelo menos um produto.' })
      return
    }
    setLinesToConfirm(lines)
  }

  async function launch(lines: ProductionLine[]) {
    try {
      await registerProduction.mutateAsync({
        items: lines.map(({ product, quantity }) => ({ productId: product.id, quantity })),
      })
      setQuantities({})
      setFeedback({ tone: 'success', message: `Produção de ${formatUnits(totalOf(lines))} lançada no estoque.` })
    } catch (error) {
      setFeedback(describeLaunchError(error))
    } finally {
      setLinesToConfirm(null)
    }
  }

  return (
    <form onSubmit={review} noValidate className="flex flex-col gap-5">
      <ul className="m-0 grid list-none gap-4 p-0 sm:grid-cols-2">
        {candidates.map((product) => (
          <li key={product.id}>
            <NumberField
              label={product.name}
              description={describeRow(product)}
              value={quantities[product.id] ?? Number.NaN}
              onChange={(quantity) => setQuantities((current) => ({ ...current, [product.id]: quantity }))}
              minValue={0}
              formatOptions={WHOLE_NUMBER}
              placeholder="0"
              isInvalid={product.id in quantityErrors}
              errorMessage={quantityErrors[product.id]}
              validationBehavior="aria"
            />
          </li>
        ))}
      </ul>
      {isStockOutdated && (
        <LoadError onRetry={() => products.refetch()}>
          Não deu para atualizar o estoque. Lançar fica bloqueado até ele carregar, para a mesma produção não entrar duas
          vezes.
        </LoadError>
      )}
      {/* Next to the button: closing the summary brings the focus back to it, far below the top on a phone. */}
      {feedback && <Alert tone={feedback.tone}>{feedback.message}</Alert>}
      <Button type="submit" isDisabled={isStockOutdated} className="self-start">
        Revisar e lançar
      </Button>
      {linesToConfirm && (
        <ConfirmDialog
          isOpen
          title="Lançar esta produção?"
          confirmLabel="Lançar no estoque"
          cancelLabel="Voltar e corrigir"
          isPending={registerProduction.isPending}
          onConfirm={() => launch(linesToConfirm)}
          onCancel={() => setLinesToConfirm(null)}
        >
          <ul className="m-0 flex list-none flex-col gap-1 p-0">
            {linesToConfirm.map(({ product, quantity }) => (
              <li key={product.id}>
                <strong>{formatUnits(quantity)}</strong> de {product.name}
              </li>
            ))}
          </ul>
          <p className="m-0 font-extrabold">Total: {formatUnits(totalOf(linesToConfirm))}</p>
        </ConfirmDialog>
      )}
    </form>
  )
}

function describeLaunchError(error: unknown): Feedback {
  if (isConnectionFailure(error)) {
    return { tone: 'warning', message: CONNECTION_DROPPED }
  }
  // The quantities are not fields of a form here, so the first field error of the API becomes the message.
  const firstFieldError = error instanceof ApiError ? Object.values(error.problem.errors ?? {})[0]?.[0] : undefined
  return { tone: 'danger', message: firstFieldError ?? describeSaveError(error, COULD_NOT_LAUNCH) }
}
