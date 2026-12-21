import { useMutation, useQueryClient } from '@tanstack/react-query'
import { callApi } from '../../lib/apiClient'
import { adminProductKeys, type ProductDetails, productPath, type ReorderProductImagesRequest } from './adminProducts'

export function useProductImages(productId: string) {
  const queryClient = useQueryClient()
  const imagesPath = `${productPath(productId)}/images`

  function showOnEveryScreen(changed: ProductDetails) {
    queryClient.setQueryData(adminProductKeys.details(productId), changed)
    queryClient.invalidateQueries({ queryKey: adminProductKeys.list() })
  }

  const add = useMutation({
    mutationFn: (photo: File) => callApi<ProductDetails>(imagesPath, { method: 'POST', file: photo }),
    onSuccess: showOnEveryScreen,
  })

  const remove = useMutation({
    mutationFn: (imageId: string) =>
      callApi<ProductDetails>(`${imagesPath}/${encodeURIComponent(imageId)}`, { method: 'DELETE' }),
    onSuccess: showOnEveryScreen,
  })

  const reorder = useMutation({
    mutationFn: (request: ReorderProductImagesRequest) =>
      callApi<ProductDetails>(imagesPath, { method: 'PUT', body: request }),
    onSuccess: showOnEveryScreen,
  })

  return { add, remove, reorder, isBusy: add.isPending || remove.isPending || reorder.isPending }
}
