import { useMutation, useQueryClient } from '@tanstack/react-query'
import { callApi } from '../../lib/apiClient'
import { adminProductKeys, PRODUCTION_PATH, type ProductionRequest } from './adminProducts'

export function useRegisterProduction() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (request: ProductionRequest) => callApi<void>(PRODUCTION_PATH, { method: 'POST', body: request }),
    // After a failure too: a production sent twice adds twice, so before sending it again the owner must see whether
    // the first one got in (docs/11). The mutation only ends after the stock is fetched again.
    onSettled: () => queryClient.invalidateQueries({ queryKey: adminProductKeys.all }),
  })
}
