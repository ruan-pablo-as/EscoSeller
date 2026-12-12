import { screen, waitFor } from '@testing-library/react'
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { authClient } from '../../lib/authClient'
import { createTestQueryClient, fakeSession, renderWithProviders, TEST_USER_ID } from '../../test/renderWithProviders'
import { myProfileQueryKey } from '../account'
import { CustomerLayout } from './CustomerLayout'

vi.mock('../../lib/authClient', () => ({ authClient: { getSession: vi.fn(), signOut: vi.fn() } }))

const routes = [{ element: <CustomerLayout />, children: [{ path: '/shop', element: <p>Vitrine</p> }] }]

function apiAnswers(status: number, body: unknown) {
  const fetchMock = vi.fn().mockResolvedValue(new Response(JSON.stringify(body), { status }))
  vi.stubGlobal('fetch', fetchMock)
  return fetchMock
}

function openTheShop(savedProfile?: object) {
  const queryClient = createTestQueryClient()
  if (savedProfile) {
    queryClient.setQueryData(myProfileQueryKey(TEST_USER_ID), savedProfile)
  }
  renderWithProviders(null, { routes, path: '/shop', session: fakeSession(), queryClient })
  return queryClient
}

describe('CustomerLayout', () => {
  beforeEach(() => {
    vi.mocked(authClient.getSession).mockResolvedValue({ data: { session: fakeSession() }, error: null } as never)
  })

  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('shows the page and, in the header, whose account is open', async () => {
    apiAnswers(200, { fullName: 'Ana Souza', isOwner: false })

    openTheShop()

    expect(await screen.findByText('Vitrine')).toBeInTheDocument()
    expect(screen.getByRole('banner')).toHaveTextContent('Ana Souza')
  })

  it('keeps the page open when refreshing the profile fails', async () => {
    const fetchMock = apiAnswers(503, {})

    const queryClient = openTheShop({ fullName: 'Ana Souza', isOwner: false })

    await waitFor(() => expect(queryClient.getQueryState(myProfileQueryKey(TEST_USER_ID))?.status).toBe('error'))
    expect(fetchMock).toHaveBeenCalled()
    expect(screen.getByText('Vitrine')).toBeInTheDocument()
    expect(screen.queryByRole('alert')).not.toBeInTheDocument()
  })

  it('explains the problem when the profile cannot be loaded', async () => {
    apiAnswers(404, {})

    openTheShop()

    expect(await screen.findByText(/Sua conta ainda não está pronta para comprar/)).toBeInTheDocument()
    expect(screen.queryByText('Vitrine')).not.toBeInTheDocument()
  })
})
