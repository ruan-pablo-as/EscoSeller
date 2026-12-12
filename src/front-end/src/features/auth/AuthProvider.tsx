import type { Session } from '@supabase/auth-js'
import { type ReactNode, useEffect, useState } from 'react'
import { authClient } from '../../lib/authClient'
import { AuthContext } from './AuthContext'

/** Keeps the current Supabase session (saved in the browser and renewed by the client) available to the app. */
export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<Session | null>(null)
  const [isLoading, setIsLoading] = useState(true)

  useEffect(() => {
    const { data } = authClient.onAuthStateChange((_event, newSession) => {
      setSession(newSession)
      setIsLoading(false)
    })
    return () => data.subscription.unsubscribe()
  }, [])

  return <AuthContext value={{ session, isLoading }}>{children}</AuthContext>
}
