import { PageHeader } from '../components/layout'
import { Card } from '../components/ui'
import { ADMIN_PRODUCTS_ROUTE, NewProductForm } from '../features/admin-products'

/** "Novo produto" (ADM-01). */
export function AdminNewProductPage() {
  return (
    <>
      <PageHeader title="Novo produto" back={{ href: ADMIN_PRODUCTS_ROUTE, label: 'Produtos' }}>
        Ele nasce como rascunho: só aparece para os clientes depois que você publicar.
      </PageHeader>
      <Card className="max-w-2xl">
        <NewProductForm />
      </Card>
    </>
  )
}
