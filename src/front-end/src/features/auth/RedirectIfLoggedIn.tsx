import { Navigate, Outlet, useLocation } from 'react-router'
import { LoadingMessage } from '../../components/ui'
import { CUSTOMER_HOME, readReturnPath } from './returnPath'
import { useAuth } from './useAuth'

/** Login and sign-up pages: whoever is already logged in (or just logged in) goes into the site. */
export function RedirectIfLoggedIn() {
  const { session, isLoading } = useAuth()
  const location = useLocation()

  if (isLoading) {
    return <LoadingMessage>Carregando…</LoadingMessage>
  }

  if (session) {
    return <Navigate to={readReturnPath(location.state) ?? CUSTOMER_HOME} replace />
  }

  return <Outlet />
}
