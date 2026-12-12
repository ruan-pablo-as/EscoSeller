import { useQueryClient } from '@tanstack/react-query'
import { useNavigate } from 'react-router'
import { authClient } from '../../lib/authClient'

/**
 * Ends the session in this browser, forgets every cached answer of the API (so the next login starts clean) and
 * goes to `destination`. The returned function takes no parameters, so it can be given straight to onPress.
 */
export function useSignOut(destination = '/') {
  const queryClient = useQueryClient()
  const navigate = useNavigate()

  return async function signOut() {
    // 'local' removes the session from this browser even without internet. The default ('global') keeps it when
    // the request fails, and the person would stay logged in without knowing.
    await authClient.signOut({ scope: 'local' })
    queryClient.clear()
    navigate(destination, { replace: true })
  }
}
