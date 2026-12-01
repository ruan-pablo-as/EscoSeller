import { useEffect, useState } from 'react'

export type ApiHealth = 'not-configured' | 'checking' | 'waking-up' | 'online' | 'offline'

// The free Render plan sleeps when idle: waking up can take close to a minute.
const ATTEMPT_TIMEOUT_MS = 15_000
export const RETRY_DELAY_MS = 5_000
export const MAX_ATTEMPTS = 4

async function isApiOnline(apiUrl: string): Promise<boolean> {
  try {
    const response = await fetch(`${apiUrl}/api/health`, { signal: AbortSignal.timeout(ATTEMPT_TIMEOUT_MS) })
    return response.ok
  } catch {
    return false
  }
}

function wait(milliseconds: number): Promise<void> {
  return new Promise((resolve) => setTimeout(resolve, milliseconds))
}

export function useApiHealth(apiUrl: string): ApiHealth {
  const [status, setStatus] = useState<ApiHealth>(apiUrl ? 'checking' : 'not-configured')

  useEffect(() => {
    if (!apiUrl) return
    let isCancelled = false

    async function checkWithRetries() {
      for (let attempt = 1; attempt <= MAX_ATTEMPTS; attempt++) {
        const isOnline = await isApiOnline(apiUrl)
        if (isCancelled) return

        if (isOnline) {
          setStatus('online')
          return
        }

        const isLastAttempt = attempt === MAX_ATTEMPTS
        if (isLastAttempt) {
          setStatus('offline')
          return
        }

        setStatus('waking-up')
        await wait(RETRY_DELAY_MS)
        if (isCancelled) return
      }
    }

    void checkWithRetries()
    return () => {
      isCancelled = true
    }
  }, [apiUrl])

  return status
}
