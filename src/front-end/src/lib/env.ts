import { withoutTrailingSlash } from './url'

/** Public configuration read at build time. VITE_* values end up in the browser: never put secrets in them. */
export const env = {
  apiUrl: withoutTrailingSlash(import.meta.env.VITE_API_URL ?? ''),
  supabaseUrl: withoutTrailingSlash(import.meta.env.VITE_SUPABASE_URL ?? ''),
  supabasePublishableKey: import.meta.env.VITE_SUPABASE_PUBLISHABLE_KEY ?? '',
}
