import type { Control } from 'react-hook-form'
import { FormCheckbox } from '../../components/form/FormCheckbox'
import { FormNumberField } from '../../components/form/FormNumberField'
import { FormTextAreaField } from '../../components/form/FormTextAreaField'
import { FormTextField } from '../../components/form/FormTextField'
import type { ProductFormValues } from './productForm'

const MONEY = { style: 'currency', currency: 'BRL' } as const

export interface ProductFieldsProps {
  control: Control<ProductFormValues>
}

/** The fields of a product (ADM-01), the same on the new product page and on the page of a product. */
export function ProductFields({ control }: ProductFieldsProps) {
  return (
    <>
      <FormTextField control={control} name="name" label="Nome" />
      <FormTextAreaField
        control={control}
        name="description"
        label="Descrição (opcional)"
        description="Aparece para os clientes na vitrine."
      />
      <FormNumberField control={control} name="unitPrice" label="Preço" formatOptions={MONEY} minValue={0} className="max-w-60" />
      <FormCheckbox
        control={control}
        name="isMadeToOrder"
        label="Sob encomenda"
        description="Vende sem estoque: você combina com o cliente e produz depois do pedido."
      />
    </>
  )
}
