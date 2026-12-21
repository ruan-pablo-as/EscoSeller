import { PageHeader } from '../components/layout'
import { ButtonLink } from '../components/ui'
import { NEW_PRODUCT_ROUTE, PRODUCTION_ROUTE, ProductList, ProductNoticeAlert } from '../features/admin-products'

/** "Produtos" in the owner panel (ADM-01). */
export function AdminProductsPage() {
  return (
    <>
      <PageHeader
        title="Produtos"
        actions={
          <>
            <ButtonLink href={PRODUCTION_ROUTE} variant="secondary">
              Lançar produção
            </ButtonLink>
            <ButtonLink href={NEW_PRODUCT_ROUTE}>Novo produto</ButtonLink>
          </>
        }
      />
      <div className="flex flex-col gap-4">
        <ProductNoticeAlert />
        <ProductList />
      </div>
    </>
  )
}
