import type { EmailOtpType } from '@supabase/auth-js'
import { useState } from 'react'
import { useSearchParams } from 'react-router'
import { authClient } from '../../lib/authClient'
import { describeAuthError } from './authErrors'

export type LinkStatus = 'waiting-for-click' | 'verifying' | 'verified' | 'failed'

/**
 * Confirms the token_hash of an e-mail link (sign-up or password recovery) only when the person clicks: e-mail
 * scanners that open the link do not use it up. Works on any device, unlike links that need the original browser.
 */
export function useEmailLinkVerification(type: EmailOtpType) {
  const [searchParams] = useSearchParams()
  const tokenHash = searchParams.get('token_hash')
  const [status, setStatus] = useState<LinkStatus>('waiting-for-click')
  const [errorMessage, setErrorMessage] = useState<string | null>(null)
  const [email, setEmail] = useState<string | null>(null)

  /** Returns true when the link was accepted. Supabase then opens a session for the account of the link. */
  async function verify(): Promise<boolean> {
    if (!tokenHash) {
      return false
    }

    setStatus('verifying')
    const { data, error } = await authClient.verifyOtp({ token_hash: tokenHash, type })
    if (error) {
      setErrorMessage(describeAuthError(error))
      setStatus('failed')
      return false
    }
    setEmail(data.user?.email ?? null)
    setStatus('verified')
    return true
  }

  return { hasToken: Boolean(tokenHash), status, errorMessage, email, verify }
}
