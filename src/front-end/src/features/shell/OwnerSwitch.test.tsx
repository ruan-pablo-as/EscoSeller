import { screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { createTestQueryClient, fakeSession, renderWithProviders, TEST_USER_ID } from '../../test/renderWithProviders'
import { type MyProfile, myProfileQueryKey } from '../account'
import { OwnerSwitch } from './OwnerSwitch'

function renderSwitchFor(profile: Partial<MyProfile>, currentArea: 'customer' | 'owner') {
  const queryClient = createTestQueryClient()
  queryClient.setQueryData(myProfileQueryKey(TEST_USER_ID), { fullName: 'Ana', isOwner: false, ...profile })
  renderWithProviders(<OwnerSwitch currentArea={currentArea} />, { session: fakeSession(), queryClient })
}

describe('OwnerSwitch (D-64)', () => {
  it('takes the owner from the customer area to the owner panel', () => {
    renderSwitchFor({ isOwner: true }, 'customer')

    expect(screen.getByRole('link', { name: 'Painel do dono' })).toHaveAttribute('href', '/admin')
  })

  it('takes the owner back to the customer area', () => {
    renderSwitchFor({ isOwner: true }, 'owner')

    expect(screen.getByRole('link', { name: 'Área do cliente' })).toHaveAttribute('href', '/shop')
  })

  it('does not exist for a customer', () => {
    renderSwitchFor({ isOwner: false }, 'customer')

    expect(screen.queryByRole('link')).not.toBeInTheDocument()
  })
})
