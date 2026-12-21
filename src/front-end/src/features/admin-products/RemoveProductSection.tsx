import { useState } from 'react'
import { useNavigate } from 'react-router'
import { Alert, type AlertTone, Button, ConfirmDialog } from '../../components/ui'
import { describeSaveError } from '../../lib/apiErrors'
import type { ProductDetails } from './adminProducts'
import { withProductNotice } from './productNotice'
import { ADMIN_PRODUCTS_ROUTE } from './productRoutes'
import { useRemoveProduct } from './useRemoveProduct'

const COULD_NOT_DELETE = 'Não foi possível excluir agora. Tente de novo em instantes.'

export interface RemoveProductSectionProps {
  product: ProductDetails
}

/** ADM-05: only a product that was never sold can be deleted (RN-03); the others are discontinued. */
export function RemoveProductSection({ product }: RemoveProductSectionProps) {
  const removeProduct = useRemoveProduct(product.id)
  const navigate = useNavigate()
  const [isConfirming, setIsConfirming] = useState(false)
  const [feedback, setFeedback] = useState<{ tone: AlertTone; message: string } | null>(null)

  async function remove() {
    setFeedback(null)
    try {
      const removal = await removeProduct.mutateAsync()
      if (removal.outcome === 'deleted') {
        navigate(ADMIN_PRODUCTS_ROUTE, { replace: true, state: withProductNotice('deleted') })
        return
      }
      setFeedback({ tone: 'warning', message: 'Ele foi vendido enquanto você decidia, então ficou descontinuado em vez de excluído.' })
    } catch (error) {
      setFeedback({ tone: 'danger', message: describeSaveError(error, COULD_NOT_DELETE) })
    }
    setIsConfirming(false)
  }

  return (
    <div className="flex flex-col gap-3">
      {feedback && <Alert tone={feedback.tone}>{feedback.message}</Alert>}
      {product.canBeDeleted ? (
        <>
          <p className="m-0">Como ele nunca foi vendido, dá para apagar de vez.</p>
          <Button variant="danger" onPress={() => setIsConfirming(true)} className="self-start">
            Excluir produto
          </Button>
        </>
      ) : (
        <p className="m-0 text-text-muted">
          Ele já foi vendido, então não pode ser excluído: os pedidos precisam dele. Para tirá-lo da vitrine, descontinue.
        </p>
      )}
      <ConfirmDialog
        isOpen={isConfirming}
        tone="danger"
        title={`Excluir "${product.name}"?`}
        confirmLabel="Excluir"
        cancelLabel="Voltar"
        isPending={removeProduct.isPending}
        onConfirm={remove}
        onCancel={() => setIsConfirming(false)}
      >
        <p className="m-0">Ele será apagado de vez. Não dá para desfazer.</p>
      </ConfirmDialog>
    </div>
  )
}
