import { useMutation, useQueryClient } from '@tanstack/react-query'
import { callApi } from '../../lib/apiClient'
import { adminProductKeys, type ChangeProductStatusRequest, type ProductDetails, productPath } from './adminProducts'

export function useChangeProductStatus(productId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (request: ChangeProductStatusRequest) =>
      callApi<ProductDetails>(`${productPath(productId)}/status`, { method: 'PUT', body: request }),
    onSuccess: (changed) => {
      queryClient.setQueryData(adminProductKeys.details(productId), changed)
      queryClient.invalidateQueries({ queryKey: adminProductKeys.list() })
    },
  })
}
