import { zodResolver } from '@hookform/resolvers/zod'
import { useQueryClient } from '@tanstack/react-query'
import { useState } from 'react'
import { useForm } from 'react-hook-form'
import { z } from 'zod'
import { FormNumberField } from '../../components/form/FormNumberField'
import { FormTextField } from '../../components/form/FormTextField'
import { showFieldErrorsFromApi } from '../../components/form/showFieldErrorsFromApi'
import { Alert, type AlertTone, Button } from '../../components/ui'
import { describeSaveError, isConnectionFailure, isOutOfDate } from '../../lib/apiErrors'
import { formatUnits } from '../../lib/format'
import { adminProductKeys, type ProductDetails } from './adminProducts'
import { useRecountStock } from './useRecountStock'

const MAX_QUANTITY = 10_000
const NOTES_MAX_LENGTH = 200
const WHOLE_NUMBER = { maximumFractionDigits: 0 } as const

const recountSchema = z.object({
  countedQuantity: z
    .number({ error: 'Informe quantas unidades você tem agora.' })
    .int('Informe um número inteiro.')
    .min(0, 'A quantidade não pode ser negativa.')
    .max(MAX_QUANTITY, 'Informe de 0 a 10.000 unidades.'),
  notes: z.string().trim().max(NOTES_MAX_LENGTH, `Use no máximo ${NOTES_MAX_LENGTH} caracteres na observação.`),
})
type RecountValues = z.infer<typeof recountSchema>
// Same order as on the screen: the first field with an error gets the focus.
const RECOUNT_FIELDS = ['countedQuantity', 'notes'] as const
const EMPTY_RECOUNT: RecountValues = { countedQuantity: Number.NaN, notes: '' }

const STOCK_CHANGED =
  'Nada foi salvo: o estoque mudou desde que a página o mostrou (uma venda, uma produção ou outra correção). Confira o estoque atual e conte de novo.'
const CONNECTION_DROPPED =
  'Não deu para confirmar se a contagem foi salva. Confira o estoque atual e, se ele ainda não for o que você contou, salve de novo.'

export interface StockRecountFormProps {
  productId: string
  /** The stock on the screen. */
  stockQuantity: number
}

/**
 * ADM-04: the owner says how many units are free to sell now and the API saves the difference (RN-23, D-83).
 * Sending the same count twice changes nothing, so a repeated tap never adds twice.
 */
export function StockRecountForm({ productId, stockQuantity }: StockRecountFormProps) {
  const recount = useRecountStock(productId)
  const queryClient = useQueryClient()
  const [feedback, setFeedback] = useState<{ tone: AlertTone; message: string } | null>(null)
  // The stock the owner saw before counting: the one on the screen when the page opened, or after the last answer
  // here. If a sale or a production changes it before the count is saved, the API refuses the count instead of
  // undoing them (D-83). It does not follow the screen, because the page fetches the stock again when the phone is
  // unlocked, which may be in the middle of a count.
  const [stockBeforeCounting, setStockBeforeCounting] = useState(stockQuantity)
  const { control, handleSubmit, setError, reset, resetField } = useForm<RecountValues>({
    resolver: zodResolver(recountSchema),
    defaultValues: EMPTY_RECOUNT,
  })

  // useRecountStock fetches the stock again before answering, so the cache already has the stock the owner sees now.
  function startTheNextCountFromTheStockOnScreen() {
    const product = queryClient.getQueryData<ProductDetails>(adminProductKeys.details(productId))
    setStockBeforeCounting(product?.stockQuantity ?? stockQuantity)
  }

  async function saveRecount(values: RecountValues) {
    setFeedback(null)
    try {
      await recount.mutateAsync({ ...values, expectedStockQuantity: stockBeforeCounting })
      reset(EMPTY_RECOUNT)
      startTheNextCountFromTheStockOnScreen()
      setFeedback({ tone: 'success', message: `Estoque atualizado para ${formatUnits(values.countedQuantity)}.` })
    } catch (error) {
      if (isOutOfDate(error)) {
        resetField('countedQuantity')
        startTheNextCountFromTheStockOnScreen()
        setFeedback({ tone: 'warning', message: STOCK_CHANGED })
      } else if (!showFieldErrorsFromApi(error, RECOUNT_FIELDS, setError)) {
        setFeedback(
          isConnectionFailure(error)
            ? { tone: 'warning', message: CONNECTION_DROPPED }
            : { tone: 'danger', message: describeSaveError(error) },
        )
      }
    }
  }

  return (
    <form onSubmit={handleSubmit(saveRecount)} noValidate className="flex flex-col gap-4">
      <div>
        <h3 className="m-0 text-base font-extrabold">Corrigir pela contagem</h3>
        <p className="m-0 text-sm text-text-muted">Depois de uma perda, um descarte ou uma contagem que não bateu.</p>
      </div>
      {feedback && <Alert tone={feedback.tone}>{feedback.message}</Alert>}
      <FormNumberField
        control={control}
        name="countedQuantity"
        label="Quantas unidades estão livres para venda agora?"
        description="Conte só o que está pronto para vender: as unidades que já são de pedidos ficam de fora."
        formatOptions={WHOLE_NUMBER}
        minValue={0}
      />
      <FormTextField
        control={control}
        name="notes"
        label="Observação (opcional)"
        description="Ex.: 2 quebrados no transporte. Não escreva nome de cliente."
      />
      <Button type="submit" isPending={recount.isPending} className="self-start">
        Salvar contagem
      </Button>
    </form>
  )
}
