/** Where to go after logging in: the protected page the person tried to open (only paths inside this site). */
export function readReturnPath(locationState: unknown): string | null {
  const from = (locationState as { from?: unknown } | null)?.from
  const isPathInsideThisSite = typeof from === 'string' && from.startsWith('/') && !from.startsWith('//')
  return isPathInsideThisSite ? from : null
}

export const CUSTOMER_HOME = '/shop'
