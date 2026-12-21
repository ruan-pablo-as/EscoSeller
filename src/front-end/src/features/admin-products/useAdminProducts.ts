import { useQuery } from '@tanstack/react-query'
import { callApi } from '../../lib/apiClient'
import { ADMIN_PRODUCTS_PATH, adminProductKeys, type ProductSummary } from './adminProducts'

export function useAdminProducts() {
  return useQuery({
    queryKey: adminProductKeys.list(),
    queryFn: () => callApi<ProductSummary[]>(ADMIN_PRODUCTS_PATH),
  })
}
