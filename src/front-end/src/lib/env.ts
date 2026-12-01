import { withoutTrailingSlash } from './url'

/** Public configuration read at build time. VITE_* values end up in the browser: never put secrets in them. */
export const env = {
  apiUrl: withoutTrailingSlash(import.meta.env.VITE_API_URL ?? ''),
}
