import { AuthApiError } from '@supabase/auth-js'
import { screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { beforeEach, describe, expect, it, vi } from 'vitest'
import { authClient } from '../../lib/authClient'
import { renderWithProviders } from '../../test/renderWithProviders'
import { ConfirmEmailPanel } from './ConfirmEmailPanel'
import { LoginForm } from './LoginForm'

vi.mock('../../lib/authClient', () => ({ authClient: { verifyOtp: vi.fn(), signOut: vi.fn() } }))
const verifyOtp = vi.mocked(authClient.verifyOtp)
const signOut = vi.mocked(authClient.signOut)

const routes = [
  { path: '/auth/confirm', element: <ConfirmEmailPanel /> },
  { path: '/login', element: <LoginForm /> },
]

function openTheLink(path = '/auth/confirm?token_hash=hash-do-link&type=email') {
  return renderWithProviders(null, { routes, path })
}

describe('ConfirmEmailPanel', () => {
  beforeEach(() => {
    verifyOtp.mockReset()
    signOut.mockReset().mockResolvedValue({ error: null })
  })

  it('confirms the e-mail only when the person clicks, so e-mail scanners do not use up the link', async () => {
    verifyOtp.mockResolvedValue({ data: { user: { email: 'ana@example.test' } }, error: null } as never)
    openTheLink()

    expect(verifyOtp).not.toHaveBeenCalled()
    await userEvent.click(screen.getByRole('button', { name: 'Confirmar meu e-mail' }))

    expect(verifyOtp).toHaveBeenCalledWith({ token_hash: 'hash-do-link', type: 'email' })
  })

  it('asks for the password after confirming, instead of entering with the session of the link (D-71)', async () => {
    verifyOtp.mockResolvedValue({ data: { user: { email: 'ana@example.test' } }, error: null } as never)
    const { router } = openTheLink()

    await userEvent.click(screen.getByRole('button', { name: 'Confirmar meu e-mail' }))

    expect(await screen.findByText('E-mail confirmado! Entre com a sua senha.')).toBeInTheDocument()
    expect(signOut).toHaveBeenCalledWith({ scope: 'local' })
    expect(router.state.location.pathname).toBe('/login')
  })

  it('explains in Portuguese when the link has expired', async () => {
    verifyOtp.mockResolvedValue({ data: {}, error: new AuthApiError('Token has expired', 403, 'otp_expired') } as never)
    openTheLink()

    await userEvent.click(screen.getByRole('button', { name: 'Confirmar meu e-mail' }))

    expect(await screen.findByRole('alert')).toHaveTextContent('Este link expirou ou já foi usado.')
    expect(signOut).not.toHaveBeenCalled()
  })

  it('explains when the link is incomplete', () => {
    openTheLink('/auth/confirm')

    expect(screen.getByRole('alert')).toHaveTextContent('Este link está incompleto.')
  })
})
