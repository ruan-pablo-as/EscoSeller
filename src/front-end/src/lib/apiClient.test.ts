import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { ApiError, callApi } from './apiClient'
import { authClient } from './authClient'

vi.mock('./authClient', () => ({ authClient: { getSession: vi.fn() } }))
const getSession = vi.mocked(authClient.getSession)

function logInWithToken(accessToken: string) {
  getSession.mockResolvedValue({ data: { session: { access_token: accessToken } }, error: null } as never)
}

function answerWith(status: number, body: unknown) {
  const fetchMock = vi.fn().mockResolvedValue(new Response(JSON.stringify(body), { status }))
  vi.stubGlobal('fetch', fetchMock)
  return fetchMock
}

describe('callApi', () => {
  beforeEach(() => {
    logInWithToken('token-da-ana')
  })

  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('sends the access token of the current login, read at the moment of the call', async () => {
    const fetchMock = answerWith(200, { fullName: 'Ana' })
    logInWithToken('token-renovado')

    await callApi('/api/me/profile')

    const [, init] = fetchMock.mock.calls[0]
    expect(init.headers.Authorization).toBe('Bearer token-renovado')
  })

  it('sends no token when nobody is logged in', async () => {
    getSession.mockResolvedValue({ data: { session: null }, error: null } as never)
    const fetchMock = answerWith(200, {})

    await callApi('/api/health')

    const [, init] = fetchMock.mock.calls[0]
    expect(init.headers).not.toHaveProperty('Authorization')
  })

  it('sends the body as JSON', async () => {
    const fetchMock = answerWith(200, {})

    await callApi('/api/me/profile', { method: 'PUT', body: { fullName: 'Ana' } })

    const [, init] = fetchMock.mock.calls[0]
    expect(init.headers['Content-Type']).toBe('application/json')
    expect(init.body).toBe('{"fullName":"Ana"}')
  })

  it('sends a file as it is, with its own type', async () => {
    const fetchMock = answerWith(200, {})
    const photo = new Blob(['jpeg'], { type: 'image/jpeg' })

    await callApi('/api/admin/products/1/images', { method: 'POST', file: photo })

    const [, init] = fetchMock.mock.calls[0]
    expect(init.headers['Content-Type']).toBe('image/jpeg')
    expect(init.body).toBe(photo)
  })

  it('gives undefined for an answer without content (204), with no body to read', async () => {
    vi.stubGlobal('fetch', vi.fn().mockResolvedValue(new Response(null, { status: 204 })))

    const result = await callApi<void>('/api/admin/stock/production', { method: 'POST', body: { items: [] } })

    expect(result).toBeUndefined()
  })

  it('turns a problem answer into an ApiError with the field messages', async () => {
    answerWith(400, { title: 'Confira os dados informados.', errors: { phone: ['Informe um telefone com DDD.'] } })

    const error = await callApi('/api/me/profile').catch((thrown: unknown) => thrown)

    expect(error).toBeInstanceOf(ApiError)
    expect((error as ApiError).status).toBe(400)
    expect((error as ApiError).fieldError('phone')).toBe('Informe um telefone com DDD.')
  })
})
