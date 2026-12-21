import { useState } from 'react'
import { Alert, Button, type ButtonVariant, ConfirmDialog } from '../../components/ui'
import { describeSaveError, isOutOfDate } from '../../lib/apiErrors'
import type { ProductDetails, ProductStatus } from './adminProducts'
import { OutOfDateAlert } from './OutOfDateAlert'
import { useChangeProductStatus } from './useChangeProductStatus'

interface StatusChange {
  to: ProductStatus
  label: string
  variant: ButtonVariant
  doneMessage: string
  /** Asked first, because the change is easy to make by mistake (D-79). */
  confirmation?: { message: string; confirmLabel: string }
}

/** The changes offered from each status (RN-01). A draft is only published; no product goes back to draft. */
const changesFrom: Record<ProductStatus, StatusChange[]> = {
  draft: [
    { to: 'active', label: 'Publicar na vitrine', variant: 'primary', doneMessage: 'Publicado: já aparece para os clientes.' },
  ],
  active: [
    { to: 'inactive', label: 'Pausar', variant: 'secondary', doneMessage: 'Produto pausado.' },
    { to: 'discontinued', label: 'Descontinuar', variant: 'secondary', doneMessage: 'Produto descontinuado.' },
  ],
  inactive: [
    { to: 'active', label: 'Voltar a vender', variant: 'primary', doneMessage: 'Produto à venda de novo.' },
    { to: 'discontinued', label: 'Descontinuar', variant: 'secondary', doneMessage: 'Produto descontinuado.' },
  ],
  discontinued: [
    {
      to: 'active',
      label: 'Reativar',
      variant: 'primary',
      doneMessage: 'Produto reativado: voltou para a vitrine.',
      confirmation: { message: 'Ele volta para a vitrine e pode ser comprado de novo.', confirmLabel: 'Reativar' },
    },
  ],
}

const statusExplanations: Record<ProductStatus, string> = {
  draft: 'Rascunho: ainda não aparece para os clientes. Publique quando nome, preço e estoque estiverem prontos.',
  active: 'À venda: aparece na vitrine e pode ser comprado.',
  inactive: 'Pausado: aparece na vitrine como "Sem previsão de retorno", mas ninguém consegue comprar.',
  discontinued: 'Descontinuado: saiu de linha e não aparece para os clientes.',
}

function isShownToCustomers(status: ProductStatus): boolean {
  return status === 'active' || status === 'inactive'
}

type Feedback = { kind: 'done'; message: string } | { kind: 'out-of-date'; message: string } | { kind: 'error'; message: string }

export interface ProductStatusPanelProps {
  product: ProductDetails
  /** Fetches the product again and gives its newest version, or undefined when it could not be fetched now. */
  onReload: () => Promise<ProductDetails | undefined>
}

/** ADM-03: what the status means now and the changes that make sense from it. */
export function ProductStatusPanel({ product, onReload }: ProductStatusPanelProps) {
  const changeStatus = useChangeProductStatus(product.id)
  const [changeToConfirm, setChangeToConfirm] = useState<StatusChange | null>(null)
  const [feedback, setFeedback] = useState<Feedback | null>(null)
  const statusBeingSaved = changeStatus.isPending ? changeStatus.variables.status : null
  const needsAPhoto = product.images.length === 0

  async function applyChange(change: StatusChange) {
    setFeedback(null)
    try {
      await changeStatus.mutateAsync({ status: change.to, expectedUpdatedAt: product.updatedAt })
      setFeedback({ kind: 'done', message: change.doneMessage })
    } catch (error) {
      setFeedback(
        isOutOfDate(error)
          ? { kind: 'out-of-date', message: error.message }
          : { kind: 'error', message: describeSaveError(error) },
      )
    } finally {
      setChangeToConfirm(null)
    }
  }

  function startChange(change: StatusChange) {
    if (change.confirmation) {
      setChangeToConfirm(change)
    } else {
      applyChange(change)
    }
  }

  async function reloadNewestVersion() {
    const newest = await onReload()
    if (newest) {
      setFeedback(null)
    }
    return newest !== undefined
  }

  return (
    <div className="flex flex-col gap-4">
      {feedback?.kind === 'done' && <Alert tone="success">{feedback.message}</Alert>}
      {feedback?.kind === 'error' && <Alert tone="danger">{feedback.message}</Alert>}
      {feedback?.kind === 'out-of-date' && <OutOfDateAlert message={feedback.message} onReload={reloadNewestVersion} />}
      <p className="m-0">{statusExplanations[product.status]}</p>
      {product.isSoldOut && <p className="m-0 text-text-muted">Está sem estoque, então aparece como "Esgotado".</p>}
      {needsAPhoto && <p className="m-0 text-text-muted">Envie ao menos uma foto para mostrar o produto na vitrine.</p>}
      <div className="flex flex-wrap gap-3">
        {changesFrom[product.status].map((change) => {
          const isAnotherChangeSaving = statusBeingSaved !== null && statusBeingSaved !== change.to
          const isBlockedWithoutAPhoto = needsAPhoto && isShownToCustomers(change.to)
          return (
            <Button
              key={change.to}
              variant={change.variant}
              onPress={() => startChange(change)}
              isPending={statusBeingSaved === change.to}
              isDisabled={isAnotherChangeSaving || isBlockedWithoutAPhoto}
            >
              {change.label}
            </Button>
          )
        })}
      </div>
      {changeToConfirm?.confirmation && (
        <ConfirmDialog
          isOpen
          title={`${changeToConfirm.label} "${product.name}"?`}
          confirmLabel={changeToConfirm.confirmation.confirmLabel}
          cancelLabel="Voltar"
          isPending={changeStatus.isPending}
          onConfirm={() => applyChange(changeToConfirm)}
          onCancel={() => setChangeToConfirm(null)}
        >
          <p className="m-0">{changeToConfirm.confirmation.message}</p>
        </ConfirmDialog>
      )}
    </div>
  )
}
