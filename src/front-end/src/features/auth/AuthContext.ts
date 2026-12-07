import type { Session } from '@supabase/auth-js'
import { createContext } from 'react'

export interface AuthState {
  /** Null when nobody is logged in. */
  session: Session | null
  /** True until the saved session has been read, so pages do not flash the login screen. */
  isLoading: boolean
}

export const AuthContext = createContext<AuthState | null>(null)
