import { type UseQueryResult, useQuery } from '@tanstack/react-query'
import { callApi } from '../../lib/apiClient'
import { adminProductKeys, type ProductDetails, productPath } from './adminProducts'

export function useAdminProduct(productId: string) {
  return useQuery({
    queryKey: adminProductKeys.details(productId),
    queryFn: () => callApi<ProductDetails>(productPath(productId)),
  })
}

/**
 * Fetches the product again. Gives undefined when that did not work: the cache would still have the older version,
 * and treating it as the newest one would hide that the product changed (D-82).
 */
export async function refetchNewestVersion(product: UseQueryResult<ProductDetails>): Promise<ProductDetails | undefined> {
  const result = await product.refetch()
  return result.isError ? undefined : result.data
}
