import { screen } from '@testing-library/react'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { myProfileQueryKey } from '../features/account'
import { redVelvet, summaryOf } from '../features/admin-products/testProducts'
import { fakeApi } from '../test/fakeApi'
import { createTestQueryClient, fakeSession, renderWithProviders, TEST_USER_ID } from '../test/renderWithProviders'
import { routes } from './routes'

vi.mock('../lib/authClient', () => ({
  authClient: { getSession: vi.fn().mockResolvedValue({ data: { session: null }, error: null }) },
}))

function openAsOwner(path: string) {
  const queryClient = createTestQueryClient()
  queryClient.setQueryData(myProfileQueryKey(TEST_USER_ID), { fullName: 'Dona da loja', isOwner: true })
  renderWithProviders(null, { routes, path, session: fakeSession(), queryClient })
}

describe('routes of the owner panel', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('opens the production screen, never a product called "production"', async () => {
    fakeApi({ 'GET /api/admin/products': { status: 200, body: [summaryOf(redVelvet)] } })

    openAsOwner('/admin/products/production')

    expect(await screen.findByRole('heading', { level: 1, name: 'Produção da semana' })).toBeInTheDocument()
  })

  it('opens the page of a product by its id', async () => {
    fakeApi({ [`GET /api/admin/products/${redVelvet.id}`]: { status: 200, body: redVelvet } })

    openAsOwner(`/admin/products/${redVelvet.id}`)

    expect(await screen.findByRole('heading', { level: 1, name: 'Cookie Red Velvet' })).toBeInTheDocument()
  })
})
