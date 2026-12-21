import { PageHeader } from '../../components/layout'
import { Alert, Card, CardTitle, LoadingMessage } from '../../components/ui'
import { ApiError } from '../../lib/apiClient'
import { formatMoney } from '../../lib/format'
import { EditProductForm } from './EditProductForm'
import { LoadError } from './LoadError'
import { ProductBadges } from './ProductBadges'
import { ProductImagesPanel } from './ProductImagesPanel'
import { ProductNoticeAlert } from './ProductNoticeAlert'
import { ADMIN_PRODUCTS_ROUTE } from './productRoutes'
import { ProductStatusPanel } from './ProductStatusPanel'
import { RemoveProductSection } from './RemoveProductSection'
import { StockPanel } from './StockPanel'
import { refetchNewestVersion, useAdminProduct } from './useAdminProduct'

const BACK_TO_LIST = { href: ADMIN_PRODUCTS_ROUTE, label: 'Produtos' }

export interface ProductOverviewProps {
  productId: string
}

/** The page of a product in the owner panel: status, photos, stock, data and removal (ADM-01 to ADM-05). */
export function ProductOverview({ productId }: ProductOverviewProps) {
  const product = useAdminProduct(productId)

  // Checked first: after a deletion in another tab, the cache may still hold the old data.
  if (product.error instanceof ApiError && product.error.status === 404) {
    return <ProductNotFound />
  }

  if (!product.data) {
    return product.isError ? (
      <LoadError onRetry={() => product.refetch()}>Não foi possível carregar o produto.</LoadError>
    ) : (
      <LoadingMessage>Carregando o produto…</LoadingMessage>
    )
  }

  const current = product.data
  const reload = () => refetchNewestVersion(product)

  return (
    <>
      <PageHeader title={current.name} back={BACK_TO_LIST} badges={<ProductBadges product={current} />}>
        {current.code} · {formatMoney(current.unitPrice)}
      </PageHeader>
      <div className="flex flex-col gap-6">
        <ProductNoticeAlert />
        <Card>
          <CardTitle>Status</CardTitle>
          <ProductStatusPanel product={current} onReload={reload} />
        </Card>
        <Card>
          <CardTitle>Fotos</CardTitle>
          <ProductImagesPanel product={current} onReload={reload} />
        </Card>
        <Card>
          <CardTitle>Estoque</CardTitle>
          <StockPanel product={current} />
        </Card>
        <Card>
          <CardTitle>Dados do produto</CardTitle>
          <EditProductForm product={current} onReload={reload} />
        </Card>
        <Card>
          <CardTitle>Excluir</CardTitle>
          <RemoveProductSection product={current} />
        </Card>
      </div>
    </>
  )
}

function ProductNotFound() {
  return (
    <>
      <PageHeader title="Produto não encontrado" back={BACK_TO_LIST} />
      <Alert tone="warning">Ele pode ter sido excluído. Volte para a lista de produtos.</Alert>
    </>
  )
}
