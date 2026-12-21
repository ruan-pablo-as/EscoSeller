import { PageHeader } from '../components/layout'
import { ButtonLink, Card, CardTitle } from '../components/ui'
import { ADMIN_PRODUCTS_ROUTE, PRODUCTION_ROUTE } from '../features/admin-products'

/** "Painel" (docs/06). Orders, customers and finances arrive in the next phases. */
export function AdminHomePage() {
  return (
    <>
      <PageHeader title="Painel">Pedidos, clientes e finanças chegam nas próximas fases.</PageHeader>
      <Card>
        <CardTitle>Catálogo</CardTitle>
        <p className="m-0 mb-4 text-text-muted">Cadastre produtos, publique na vitrine e lance a produção da semana.</p>
        <div className="flex flex-wrap gap-3">
          <ButtonLink href={ADMIN_PRODUCTS_ROUTE}>Produtos</ButtonLink>
          <ButtonLink href={PRODUCTION_ROUTE} variant="secondary">
            Lançar produção
          </ButtonLink>
        </div>
      </Card>
    </>
  )
}
