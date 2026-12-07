import { AuthClient } from '@supabase/auth-js'
import { env } from './env'

/**
 * Supabase is used only for login (docs/06): this package talks to Supabase Auth and nothing else, so the front-end
 * has no way to query the database. All data goes through our API.
 *
 * The links in the e-mails carry a token_hash that our pages confirm with a button (ConfirmEmailPage,
 * ResetPasswordPage), which works on another device and is not used up by e-mail scanners. That is why the
 * session is never read from the URL.
 */
export const authClient = new AuthClient({
  url: `${env.supabaseUrl}/auth/v1`,
  headers: { apikey: env.supabasePublishableKey },
  storageKey: 'escoseller-auth',
  persistSession: true,
  autoRefreshToken: true,
  detectSessionInUrl: false,
})
