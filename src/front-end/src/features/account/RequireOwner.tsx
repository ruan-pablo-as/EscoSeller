import { Navigate, Outlet } from 'react-router'
import { CUSTOMER_HOME } from '../auth'
import { LoadingMessage } from '../../components/ui'
import { useMyProfile } from './useMyProfile'

/** The owner panel. Only hides the screens: the API checks AdminOnly on every admin request (docs/05). */
export function RequireOwner() {
  const profile = useMyProfile()

  if (profile.isPending) {
    return <LoadingMessage>Carregando…</LoadingMessage>
  }

  if (!profile.data?.isOwner) {
    return <Navigate to={CUSTOMER_HOME} replace />
  }

  return <Outlet />
}
