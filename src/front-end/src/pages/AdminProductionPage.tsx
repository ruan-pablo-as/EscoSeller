import { PageHeader } from '../components/layout'
import { Card } from '../components/ui'
import { ADMIN_PRODUCTS_ROUTE, ProductionForm } from '../features/admin-products'

/** "Produção da semana" (ADM-04, D-81). */
export function AdminProductionPage() {
  return (
    <>
      <PageHeader title="Produção da semana" back={{ href: ADMIN_PRODUCTS_ROUTE, label: 'Produtos' }}>
        Informe quanto você produziu de cada produto. Tudo entra no estoque de uma vez, depois que você conferir o resumo.
      </PageHeader>
      <Card>
        <ProductionForm />
      </Card>
    </>
  )
}
