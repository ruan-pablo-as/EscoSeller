import { zodResolver } from '@hookform/resolvers/zod'
import { useState } from 'react'
import { useForm } from 'react-hook-form'
import { useNavigate } from 'react-router'
import { showFieldErrorsFromApi } from '../../components/form/showFieldErrorsFromApi'
import { Alert, Button } from '../../components/ui'
import { describeSaveError, isConnectionFailure } from '../../lib/apiErrors'
import { EMPTY_PRODUCT, PRODUCT_FIELDS, productFormSchema, type ProductFormValues } from './productForm'
import { ProductFields } from './ProductFields'
import { withProductNotice } from './productNotice'
import { productRoute } from './productRoutes'
import { useCreateProduct } from './useCreateProduct'

const CONNECTION_DROPPED =
  'A conexão caiu antes da resposta. Confira na lista de produtos se ele foi criado antes de tentar de novo.'

/** ADM-01: the new product is born as a draft, hidden from the customers (D-78), and its page opens next. */
export function NewProductForm() {
  const createProduct = useCreateProduct()
  const navigate = useNavigate()
  const [formError, setFormError] = useState<string | null>(null)
  const { control, handleSubmit, setError } = useForm<ProductFormValues>({
    resolver: zodResolver(productFormSchema),
    defaultValues: EMPTY_PRODUCT,
  })

  async function create(values: ProductFormValues) {
    setFormError(null)
    try {
      const created = await createProduct.mutateAsync(values)
      navigate(productRoute(created.id), { state: withProductNotice('created') })
    } catch (error) {
      if (!showFieldErrorsFromApi(error, PRODUCT_FIELDS, setError)) {
        setFormError(isConnectionFailure(error) ? CONNECTION_DROPPED : describeSaveError(error))
      }
    }
  }

  return (
    <form onSubmit={handleSubmit(create)} noValidate className="flex flex-col gap-4">
      {formError && <Alert tone="danger">{formError}</Alert>}
      <ProductFields control={control} />
      <Button type="submit" isPending={createProduct.isPending} className="self-start">
        Criar rascunho
      </Button>
    </form>
  )
}
