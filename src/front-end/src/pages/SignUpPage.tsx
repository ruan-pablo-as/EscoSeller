import { Link } from '../components/ui'
import { SignUpForm } from '../features/auth'
import { CenteredPage } from '../components/layout'

export function SignUpPage() {
  return (
    <CenteredPage title="Criar conta">
      <SignUpForm />
      <p className="m-0 mt-5 text-sm">
        Já tem conta? <Link href="/login">Entrar</Link>
      </p>
    </CenteredPage>
  )
}
