import { screen } from '@testing-library/react'
import { describe, expect, it, vi } from 'vitest'
import { createTestQueryClient, fakeSession, renderWithProviders, TEST_USER_ID } from '../../test/renderWithProviders'
import type { MyProfile } from './myProfile'
import { RequireOwner } from './RequireOwner'
import { myProfileQueryKey } from './useMyProfile'

// The profile request never answers, so a test without a profile in the cache sees the loading state.
vi.mock('../../lib/authClient', () => ({ authClient: { getSession: vi.fn(() => new Promise(() => {})) } }))

const routes = [
  { path: '/shop', element: <p>Área do cliente</p> },
  { element: <RequireOwner />, children: [{ path: '/admin', element: <p>Painel do dono</p> }] },
]

function openTheOwnerPanel(profile?: Pick<MyProfile, 'isOwner'>) {
  const queryClient = createTestQueryClient()
  if (profile) {
    queryClient.setQueryData(myProfileQueryKey(TEST_USER_ID), { fullName: 'Ana', ...profile })
  }
  renderWithProviders(null, { routes, path: '/admin', session: fakeSession(), queryClient })
}

describe('RequireOwner', () => {
  it('shows the owner panel to the owner', () => {
    openTheOwnerPanel({ isOwner: true })

    expect(screen.getByText('Painel do dono')).toBeInTheDocument()
  })

  it('sends a customer to the customer area', () => {
    openTheOwnerPanel({ isOwner: false })

    expect(screen.getByText('Área do cliente')).toBeInTheDocument()
  })

  it('waits for the profile before deciding', () => {
    openTheOwnerPanel()

    expect(screen.getByRole('status')).toHaveTextContent('Carregando…')
  })
})
