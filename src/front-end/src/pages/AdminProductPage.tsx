import { useParams } from 'react-router'
import { ProductOverview } from '../features/admin-products'

/** The page of one product (ADM-01, ADM-03 to ADM-05). The key starts it fresh when another product opens. */
export function AdminProductPage() {
  const { productId = '' } = useParams()

  return <ProductOverview key={productId} productId={productId} />
}
