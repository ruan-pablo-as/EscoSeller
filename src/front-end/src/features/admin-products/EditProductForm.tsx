import { zodResolver } from '@hookform/resolvers/zod'
import { useEffect, useRef, useState } from 'react'
import { useForm } from 'react-hook-form'
import { showFieldErrorsFromApi } from '../../components/form/showFieldErrorsFromApi'
import { Alert, Button } from '../../components/ui'
import { describeSaveError, isOutOfDate } from '../../lib/apiErrors'
import type { ProductDetails } from './adminProducts'
import { OutOfDateAlert } from './OutOfDateAlert'
import { haveSameValues, PRODUCT_FIELDS, productFormSchema, type ProductFormValues, toFormValues } from './productForm'
import { ProductFields } from './ProductFields'
import { useUpdateProduct } from './useUpdateProduct'

export interface EditProductFormProps {
  product: ProductDetails
  /** Fetches the product again and gives its newest version, or undefined when it could not be fetched now. */
  onReload: () => Promise<ProductDetails | undefined>
}

type Feedback = { kind: 'saved' } | { kind: 'out-of-date'; message: string } | { kind: 'error'; message: string }

/** ADM-01: name, description, price and "sob encomenda" of an existing product. */
export function EditProductForm({ product, onReload }: EditProductFormProps) {
  const updateProduct = useUpdateProduct(product.id)
  const [feedback, setFeedback] = useState<Feedback | null>(null)
  const { control, handleSubmit, setError, reset, getValues } = useForm<ProductFormValues>({
    resolver: zodResolver(productFormSchema),
    defaultValues: toFormValues(product),
  })
  // The version the values on the screen came from. Saving sends it back, so the API refuses the save when the
  // product changed in another tab after that (D-82), instead of silently undoing that change.
  const editedVersion = useRef(product)

  // A newer version arrived: a status change on this page, a reload, or a refetch when the tab gets the focus back.
  useEffect(() => {
    const edited = editedVersion.current
    if (product.updatedAt === edited.updatedAt) {
      return
    }

    const editedValues = toFormValues(edited)
    const hasSameEditableData = haveSameValues(toFormValues(product), editedValues)
    const isFormUntouched = haveSameValues(getValues(), editedValues)
    if (hasSameEditableData) {
      editedVersion.current = product
    } else if (isFormUntouched) {
      editedVersion.current = product
      reset(toFormValues(product))
    }
    // Otherwise the data changed elsewhere while something was typed here. The typed values stay, so they are not
    // lost, and saving gets the refusal of the API until the owner reloads (D-82).
  }, [product, getValues, reset])

  async function save(values: ProductFormValues) {
    setFeedback(null)
    try {
      const saved = await updateProduct.mutateAsync({ ...values, expectedUpdatedAt: editedVersion.current.updatedAt })
      editedVersion.current = saved
      reset(toFormValues(saved))
      setFeedback({ kind: 'saved' })
    } catch (error) {
      if (isOutOfDate(error)) {
        setFeedback({ kind: 'out-of-date', message: error.message })
      } else if (!showFieldErrorsFromApi(error, PRODUCT_FIELDS, setError)) {
        setFeedback({ kind: 'error', message: describeSaveError(error) })
      }
    }
  }

  async function reloadNewestVersion() {
    const newest = await onReload()
    if (!newest) {
      return false
    }
    editedVersion.current = newest
    reset(toFormValues(newest))
    setFeedback(null)
    return true
  }

  return (
    // save reads a ref, which only code outside of rendering may do. The linter cannot tell that handleSubmit(save)
    // just wraps save, so the wrapping happens here, when the form is sent.
    <form onSubmit={(event) => handleSubmit(save)(event)} noValidate className="flex flex-col gap-4">
      {feedback?.kind === 'saved' && <Alert tone="success">Dados salvos.</Alert>}
      {feedback?.kind === 'error' && <Alert tone="danger">{feedback.message}</Alert>}
      {feedback?.kind === 'out-of-date' && (
        <OutOfDateAlert message={feedback.message} onReload={reloadNewestVersion}>
          <p className="m-0 mt-1">Ao recarregar, o que você digitou aqui dá lugar aos dados atuais.</p>
        </OutOfDateAlert>
      )}
      <ProductFields control={control} />
      <Button type="submit" isPending={updateProduct.isPending} className="self-start">
        Salvar dados
      </Button>
    </form>
  )
}
