import { CenteredPage } from '../components/layout'
import { ConfirmEmailPanel } from '../features/auth'

export function ConfirmEmailPage() {
  return (
    <CenteredPage title="Confirmar e-mail">
      <ConfirmEmailPanel />
    </CenteredPage>
  )
}
