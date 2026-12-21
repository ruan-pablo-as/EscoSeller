import { useInfiniteQuery } from '@tanstack/react-query'
import { callApi } from '../../lib/apiClient'
import { adminProductKeys, productPath, type StockMovementPage } from './adminProducts'

const PAGE_SIZE = 20

/** The stock history of a product, newest first, one page at a time ("Mostrar mais"). */
export function useStockMovements(productId: string) {
  return useInfiniteQuery({
    queryKey: adminProductKeys.stockMovements(productId),
    queryFn: ({ pageParam }) =>
      callApi<StockMovementPage>(`${productPath(productId)}/stock-movements?page=${pageParam}&pageSize=${PAGE_SIZE}`),
    initialPageParam: 1,
    getNextPageParam: (lastPage, _allPages, lastPageNumber) =>
      lastPageNumber * PAGE_SIZE < lastPage.totalCount ? lastPageNumber + 1 : undefined,
  })
}
