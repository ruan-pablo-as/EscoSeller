import { useMutation, useQueryClient } from '@tanstack/react-query'
import { callApi } from '../../lib/apiClient'
import { ADMIN_PRODUCTS_PATH, adminProductKeys, type ProductData, type ProductDetails } from './adminProducts'

export function useCreateProduct() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (data: ProductData) => callApi<ProductDetails>(ADMIN_PRODUCTS_PATH, { method: 'POST', body: data }),
    onSuccess: (created) => {
      queryClient.setQueryData(adminProductKeys.details(created.id), created)
      queryClient.invalidateQueries({ queryKey: adminProductKeys.list() })
    },
  })
}
