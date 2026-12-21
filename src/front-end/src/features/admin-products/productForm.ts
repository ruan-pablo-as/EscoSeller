import { z } from 'zod'
import type { ProductDetails } from './adminProducts'

const NAME_MAX_LENGTH = 80
const DESCRIPTION_MAX_LENGTH = 1000
const MAX_UNIT_PRICE = 9999.99

/** The limits of the API (RN-01), checked before sending so the message appears right away. */
export const productFormSchema = z.object({
  name: z
    .string()
    .trim()
    .min(1, 'Informe o nome do produto.')
    .max(NAME_MAX_LENGTH, `Use no máximo ${NAME_MAX_LENGTH} caracteres.`),
  description: z.string().trim().max(DESCRIPTION_MAX_LENGTH, `Use no máximo ${DESCRIPTION_MAX_LENGTH} caracteres.`),
  unitPrice: z
    .number({ error: 'Informe o preço.' })
    .positive('O preço precisa ser maior que zero.')
    .max(MAX_UNIT_PRICE, 'Informe um preço de até R$ 9.999,99.'),
  isMadeToOrder: z.boolean(),
})

export type ProductFormValues = z.infer<typeof productFormSchema>

/** Same order as on the screen: the first field with an error gets the focus. */
export const PRODUCT_FIELDS = ['name', 'description', 'unitPrice', 'isMadeToOrder'] as const

export const EMPTY_PRODUCT: ProductFormValues = { name: '', description: '', unitPrice: Number.NaN, isMadeToOrder: false }

export function toFormValues(product: ProductDetails): ProductFormValues {
  return {
    name: product.name,
    description: product.description ?? '',
    unitPrice: product.unitPrice,
    isMadeToOrder: product.isMadeToOrder,
  }
}

/** Compares the values the way the API saves them: without the spaces around the texts. */
export function haveSameValues(first: ProductFormValues, second: ProductFormValues): boolean {
  return (
    first.name.trim() === second.name.trim() &&
    first.description.trim() === second.description.trim() &&
    first.unitPrice === second.unitPrice &&
    first.isMadeToOrder === second.isMadeToOrder
  )
}
