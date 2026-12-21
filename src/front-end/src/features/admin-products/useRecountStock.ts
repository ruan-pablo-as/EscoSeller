import { useMutation, useQueryClient } from '@tanstack/react-query'
import { callApi } from '../../lib/apiClient'
import { adminProductKeys, productPath, type StockRecountRequest } from './adminProducts'

export function useRecountStock(productId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (request: StockRecountRequest) =>
      callApi<void>(`${productPath(productId)}/stock-adjustments`, { method: 'POST', body: request }),
    // After a failure too: if the connection dropped, the recount may have been saved. The mutation only ends after
    // the stock on the screen is fetched again, so the button stays busy until the owner sees the real stock.
    onSettled: () => queryClient.invalidateQueries({ queryKey: adminProductKeys.all }),
  })
}
