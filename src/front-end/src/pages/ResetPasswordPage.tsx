import { CenteredPage } from '../components/layout'
import { ResetPasswordPanel } from '../features/auth'

export function ResetPasswordPage() {
  return (
    <CenteredPage title="Criar senha nova">
      <ResetPasswordPanel />
    </CenteredPage>
  )
}
