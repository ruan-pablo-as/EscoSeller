import { QueryClient } from '@tanstack/react-query'
import { ApiError } from '../lib/apiClient'

const MAX_RETRIES = 2

/** Retries only what can get better by itself (network, server waking up); a 4xx answer will not change. */
function shouldRetry(failureCount: number, error: Error): boolean {
  const isClientError = error instanceof ApiError && error.status < 500
  return !isClientError && failureCount < MAX_RETRIES
}

export function createQueryClient() {
  return new QueryClient({ defaultOptions: { queries: { retry: shouldRetry } } })
}
