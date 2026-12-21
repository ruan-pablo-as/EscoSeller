import { useMutation, useQueryClient } from '@tanstack/react-query'
import { callApi } from '../../lib/apiClient'
import { adminProductKeys, type ProductDetails, productPath, type UpdateProductRequest } from './adminProducts'

export function useUpdateProduct(productId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (request: UpdateProductRequest) =>
      callApi<ProductDetails>(productPath(productId), { method: 'PUT', body: request }),
    onSuccess: (saved) => {
      queryClient.setQueryData(adminProductKeys.details(productId), saved)
      queryClient.invalidateQueries({ queryKey: adminProductKeys.list() })
    },
  })
}
