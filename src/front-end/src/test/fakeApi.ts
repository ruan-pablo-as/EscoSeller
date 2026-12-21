import { vi } from 'vitest'

export interface FakeAnswer {
  status: number
  body?: unknown
}

/**
 * A call the page made, for the assertions. The path keeps the query string, e.g. "?page=2&pageSize=20". A file
 * stays as the Blob that was sent.
 */
export interface ApiCall {
  method: string
  path: string
  body: unknown
}

/** Answer that simulates a dropped connection: fetch fails without any answer from the API. */
export const CONNECTION_DROP: FakeAnswer = { status: -1 }

type Answer = FakeAnswer | ((call: ApiCall) => FakeAnswer)

/**
 * Replaces fetch with answers by "METHOD /path" (without the query string). A list gives one answer per call and
 * repeats the last one. A route that is missing answers 404. Returns every call, in order.
 */
function readSentBody(body: RequestInit['body']): unknown {
  if (body instanceof Blob) {
    return body
  }
  return body ? JSON.parse(String(body)) : undefined
}

export function fakeApi(routes: Record<string, Answer | Answer[]>) {
  const calls: ApiCall[] = []
  const callsPerRoute = new Map<string, number>()

  const fetchMock = vi.fn(async (input: string, init: RequestInit = {}) => {
    const url = new URL(input, 'http://localhost')
    const call: ApiCall = {
      method: init.method ?? 'GET',
      path: url.pathname + url.search,
      body: readSentBody(init.body),
    }
    calls.push(call)

    const routeKey = `${call.method} ${url.pathname}`
    const answers = routes[routeKey] ?? { status: 404 }
    const callNumber = callsPerRoute.get(routeKey) ?? 0
    callsPerRoute.set(routeKey, callNumber + 1)
    const answer = Array.isArray(answers) ? answers[Math.min(callNumber, answers.length - 1)] : answers
    const { status, body } = typeof answer === 'function' ? answer(call) : answer

    if (status === CONNECTION_DROP.status) {
      throw new TypeError('Failed to fetch')
    }
    return new Response(body === undefined ? null : JSON.stringify(body), { status })
  })

  vi.stubGlobal('fetch', fetchMock)
  return { calls }
}
