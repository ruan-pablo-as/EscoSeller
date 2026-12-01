import { act, renderHook } from '@testing-library/react'
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { MAX_ATTEMPTS, RETRY_DELAY_MS, useApiHealth } from './useApiHealth'

const API_URL = 'https://api.example.test'

type FakeResponse = 'ok' | 'server-error' | 'network-failure'

const fakeResponses: Record<FakeResponse, () => Promise<Response>> = {
  ok: () => Promise.resolve(new Response(null, { status: 200 })),
  'server-error': () => Promise.resolve(new Response(null, { status: 503 })),
  'network-failure': () => Promise.reject(new TypeError('Failed to fetch')),
}

/** Replaces the global fetch with one that answers each call with the next fake response, in order. */
function mockFetchResponses(...responses: FakeResponse[]) {
  const fetchMock = vi.fn()
  for (const response of responses) {
    fetchMock.mockImplementationOnce(fakeResponses[response])
  }
  vi.stubGlobal('fetch', fetchMock)
  return fetchMock
}

/** Moves the fake clock forward and lets React apply the resulting state updates. */
async function advanceTime(milliseconds: number) {
  await act(() => vi.advanceTimersByTimeAsync(milliseconds))
}

describe('useApiHealth', () => {
  beforeEach(() => {
    vi.useFakeTimers()
  })

  afterEach(() => {
    vi.useRealTimers()
    vi.unstubAllGlobals()
  })

  it('reports "not-configured" and calls nothing when there is no API URL', () => {
    const fetchMock = mockFetchResponses()

    const { result } = renderHook(() => useApiHealth(''))

    expect(result.current).toBe('not-configured')
    expect(fetchMock).not.toHaveBeenCalled()
  })

  it('reports "online" when the health endpoint answers', async () => {
    mockFetchResponses('ok')

    const { result } = renderHook(() => useApiHealth(API_URL))
    await advanceTime(0)

    expect(result.current).toBe('online')
  })

  it('waits between attempts while the server wakes up', async () => {
    const fetchMock = mockFetchResponses('network-failure', 'server-error', 'ok')

    const { result } = renderHook(() => useApiHealth(API_URL))
    await advanceTime(0)

    expect(result.current).toBe('waking-up')
    expect(fetchMock).toHaveBeenCalledTimes(1)

    await advanceTime(RETRY_DELAY_MS)
    expect(fetchMock).toHaveBeenCalledTimes(2)

    await advanceTime(RETRY_DELAY_MS)
    expect(fetchMock).toHaveBeenCalledTimes(3)
    expect(result.current).toBe('online')
  })

  it('reports "offline" after every attempt fails', async () => {
    const failures = Array<FakeResponse>(MAX_ATTEMPTS).fill('network-failure')
    const fetchMock = mockFetchResponses(...failures)

    const { result } = renderHook(() => useApiHealth(API_URL))
    await advanceTime(RETRY_DELAY_MS * MAX_ATTEMPTS)

    expect(result.current).toBe('offline')
    expect(fetchMock).toHaveBeenCalledTimes(MAX_ATTEMPTS)
  })
})
