import { useMutation, useQueryClient } from '@tanstack/react-query'
import { callApi } from '../../lib/apiClient'
import { adminProductKeys, productPath, type ProductRemoval } from './adminProducts'

/** RN-03: deletes a product that was never sold; one that was sold is discontinued instead. */
export function useRemoveProduct(productId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: () => callApi<ProductRemoval>(productPath(productId), { method: 'DELETE' }),
    onSuccess: (removal) => {
      // A deleted product is not fetched again: its page is left right away.
      if (removal.outcome === 'discontinued') {
        queryClient.invalidateQueries({ queryKey: adminProductKeys.details(productId) })
      }
      queryClient.invalidateQueries({ queryKey: adminProductKeys.list() })
    },
    // The connection may have dropped after the deletion got in: trying again would then get a 404 forever. Fetched
    // again, the page shows "Produto não encontrado", or what changed (such as a sale that blocks the deletion).
    onError: () => queryClient.invalidateQueries({ queryKey: adminProductKeys.all }),
  })
}
