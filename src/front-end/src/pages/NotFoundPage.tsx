import { Link } from '../components/ui'
import { CenteredPage } from '../components/layout'

export function NotFoundPage() {
  return (
    <CenteredPage title="Página não encontrada">
      <Link href="/">Voltar para o início</Link>
    </CenteredPage>
  )
}
