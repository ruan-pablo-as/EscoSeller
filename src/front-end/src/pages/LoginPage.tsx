import { Link } from '../components/ui'
import { LoginForm } from '../features/auth'
import { CenteredPage } from '../components/layout'

export function LoginPage() {
  return (
    <CenteredPage title="Entrar">
      <LoginForm />
      <div className="mt-5 flex flex-col gap-2 text-sm">
        <Link href="/forgot-password">Esqueci a senha</Link>
        <p className="m-0">
          Ainda não tem conta? <Link href="/sign-up">Criar conta</Link>
        </p>
      </div>
    </CenteredPage>
  )
}
