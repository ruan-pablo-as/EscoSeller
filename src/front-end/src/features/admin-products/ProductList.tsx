import { ButtonLink, Disclosure, EmptyState, SkeletonList } from '../../components/ui'
import type { ProductSummary } from './adminProducts'
import { LoadError } from './LoadError'
import { ProductListItem } from './ProductListItem'
import { NEW_PRODUCT_ROUTE } from './productRoutes'
import { useAdminProducts } from './useAdminProducts'

/** ADM-01: every product by name; the discontinued ones wait closed at the end of the list. */
export function ProductList() {
  const products = useAdminProducts()

  if (!products.data) {
    return products.isError ? (
      <LoadError onRetry={() => products.refetch()}>Não foi possível carregar os produtos.</LoadError>
    ) : (
      <SkeletonList label="Carregando produtos…" />
    )
  }

  if (products.data.length === 0) {
    return (
      <EmptyState title="Nenhum produto ainda" action={<ButtonLink href={NEW_PRODUCT_ROUTE}>Novo produto</ButtonLink>}>
        Cadastre o primeiro: ele nasce como rascunho e só aparece para os clientes depois que você publicar.
      </EmptyState>
    )
  }

  const discontinued = products.data.filter((product) => product.status === 'discontinued')
  const inTheLine = products.data.filter((product) => product.status !== 'discontinued')

  return (
    <div className="flex flex-col gap-6">
      {inTheLine.length > 0 ? (
        <ProductItems products={inTheLine} />
      ) : (
        <p className="m-0 text-text-muted">Todos os produtos estão descontinuados.</p>
      )}
      {discontinued.length > 0 && (
        <Disclosure title={`Descontinuados (${discontinued.length})`}>
          <ProductItems products={discontinued} />
        </Disclosure>
      )}
    </div>
  )
}

function ProductItems({ products }: { products: ProductSummary[] }) {
  return (
    <ul className="m-0 flex list-none flex-col gap-3 p-0">
      {products.map((product) => (
        <li key={product.id}>
          <ProductListItem product={product} />
        </li>
      ))}
    </ul>
  )
}
