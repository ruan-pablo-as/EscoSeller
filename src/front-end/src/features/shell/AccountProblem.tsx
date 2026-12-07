import { Alert, Button } from '../../components/ui'
import { ApiError } from '../../lib/apiClient'
import { useSignOut } from './useSignOut'

export interface AccountProblemProps {
  error: Error
  onRetry: () => void
}

/** Explains why the logged-in area could not open, with the way out that fits the error. */
export function AccountProblem({ error, onRetry }: AccountProblemProps) {
  const status = error instanceof ApiError ? error.status : null

  if (status === 401) {
    return <SessionExpired />
  }

  if (status === 403 || status === 404) {
    return <AccountNotReady />
  }

  return <ServerUnavailable onRetry={onRetry} />
}

/** The API refused the login (e.g. it could not be renewed): logging in again fixes it. */
function SessionExpired() {
  const logInAgain = useSignOut('/login')

  return (
    <div className="flex flex-col gap-4 p-5">
      <Alert tone="warning">Sua sessão expirou. Entre de novo.</Alert>
      <Button onPress={logInAgain}>Entrar de novo</Button>
    </div>
  )
}

/** The login works but the customer is missing: it was not created (D-58) or was removed (RN-19). */
function AccountNotReady() {
  const signOut = useSignOut()

  return (
    <div className="flex flex-col gap-4 p-5">
      <Alert tone="warning">Sua conta ainda não está pronta para comprar. Fale com a loja para liberar.</Alert>
      <Button variant="secondary" onPress={signOut}>
        Sair
      </Button>
    </div>
  )
}

/** Anything else is temporary, e.g. the server waking up (free plan, docs/08). */
function ServerUnavailable({ onRetry }: Pick<AccountProblemProps, 'onRetry'>) {
  return (
    <div className="flex flex-col gap-4 p-5">
      <Alert tone="danger">Não foi possível falar com o servidor. Ele pode estar acordando; tente de novo.</Alert>
      <Button onPress={onRetry}>Tentar de novo</Button>
    </div>
  )
}
