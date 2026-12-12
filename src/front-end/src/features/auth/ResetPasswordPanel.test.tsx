import { AuthRetryableFetchError } from '@supabase/auth-js'
import { screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { beforeEach, describe, expect, it, vi } from 'vitest'
import { authClient } from '../../lib/authClient'
import { renderWithProviders } from '../../test/renderWithProviders'
import { LoginForm } from './LoginForm'
import { ResetPasswordPanel } from './ResetPasswordPanel'

vi.mock('../../lib/authClient', () => ({ authClient: { verifyOtp: vi.fn(), updateUser: vi.fn(), signOut: vi.fn() } }))
const verifyOtp = vi.mocked(authClient.verifyOtp)
const updateUser = vi.mocked(authClient.updateUser)
const signOut = vi.mocked(authClient.signOut)

const routes = [
  { path: '/auth/reset-password', element: <ResetPasswordPanel /> },
  { path: '/login', element: <LoginForm /> },
]

async function openTheLinkAndSave(newPassword: string) {
  const rendered = renderWithProviders(null, { routes, path: '/auth/reset-password?token_hash=hash-do-link&type=recovery' })
  await userEvent.click(screen.getByRole('button', { name: 'Continuar' }))
  await userEvent.type(await screen.findByLabelText('Nova senha'), newPassword)
  await userEvent.type(screen.getByLabelText('Repita a nova senha'), newPassword)
  await userEvent.click(screen.getByRole('button', { name: 'Salvar senha' }))
  return rendered
}

describe('ResetPasswordPanel', () => {
  beforeEach(() => {
    verifyOtp.mockReset().mockResolvedValue({ data: { user: { email: 'ana@example.test' } }, error: null } as never)
    updateUser.mockReset().mockResolvedValue({ data: {}, error: null } as never)
    signOut.mockReset().mockResolvedValue({ error: null })
  })

  it('shows which account the link opened, before the new password is typed', async () => {
    renderWithProviders(null, { routes, path: '/auth/reset-password?token_hash=hash-do-link&type=recovery' })

    await userEvent.click(screen.getByRole('button', { name: 'Continuar' }))

    expect(await screen.findByText('ana@example.test')).toBeInTheDocument()
    expect(verifyOtp).toHaveBeenCalledWith({ token_hash: 'hash-do-link', type: 'recovery' })
  })

  it('saves the password, ends every session and asks to log in with the new password (D-71)', async () => {
    const { router } = await openTheLinkAndSave('biscoito2027')

    expect(await screen.findByText('Senha alterada. Entre com a senha nova.')).toBeInTheDocument()
    expect(updateUser).toHaveBeenCalledWith({ password: 'biscoito2027' })
    expect(signOut).toHaveBeenCalledWith()
    expect(router.state.location.pathname).toBe('/login')
  })

  it('still closes the session of this browser when ending the others fails', async () => {
    signOut.mockResolvedValueOnce({ error: new AuthRetryableFetchError('Failed to fetch', 0) })

    await openTheLinkAndSave('biscoito2027')

    expect(await screen.findByText('Senha alterada. Entre com a senha nova.')).toBeInTheDocument()
    expect(signOut).toHaveBeenLastCalledWith({ scope: 'local' })
  })
})
