import { Navigate, Outlet, useLocation } from 'react-router'
import { LoadingMessage } from '../../components/ui'
import { useAuth } from './useAuth'

/** Pages of the logged-in area. Without a session, sends to the login and comes back afterwards. */
export function RequireAuth() {
  const { session, isLoading } = useAuth()
  const location = useLocation()

  if (isLoading) {
    return <LoadingMessage>Carregando…</LoadingMessage>
  }

  if (!session) {
    return <Navigate to="/login" replace state={{ from: location.pathname }} />
  }

  return <Outlet />
}
