import { Link } from '../components/ui'
import { ForgotPasswordForm } from '../features/auth'
import { CenteredPage } from '../components/layout'

export function ForgotPasswordPage() {
  return (
    <CenteredPage title="Esqueci a senha">
      <ForgotPasswordForm />
      <p className="m-0 mt-5 text-sm">
        <Link href="/login">Voltar para o login</Link>
      </p>
    </CenteredPage>
  )
}
