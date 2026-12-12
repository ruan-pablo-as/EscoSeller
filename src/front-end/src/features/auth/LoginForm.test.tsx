import { AuthApiError } from '@supabase/auth-js'
import { screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { beforeEach, describe, expect, it, vi } from 'vitest'
import { authClient } from '../../lib/authClient'
import { renderWithProviders } from '../../test/renderWithProviders'
import { LoginForm } from './LoginForm'

vi.mock('../../lib/authClient', () => ({ authClient: { signInWithPassword: vi.fn() } }))
const signInWithPassword = vi.mocked(authClient.signInWithPassword)

async function logIn(email: string, password: string) {
  await userEvent.type(screen.getByLabelText('E-mail'), email)
  await userEvent.type(screen.getByLabelText('Senha'), password)
  await userEvent.click(screen.getByRole('button', { name: 'Entrar' }))
}

describe('LoginForm', () => {
  beforeEach(() => {
    signInWithPassword.mockReset()
  })

  it('logs in with the typed e-mail and password', async () => {
    signInWithPassword.mockResolvedValue({ data: {}, error: null } as never)
    renderWithProviders(<LoginForm />)

    await logIn('ana@example.test', 'cookies2026')

    expect(signInWithPassword).toHaveBeenCalledWith({ email: 'ana@example.test', password: 'cookies2026' })
  })

  it('explains in Portuguese when the password is wrong', async () => {
    signInWithPassword.mockResolvedValue({
      data: {},
      error: new AuthApiError('Invalid login credentials', 400, 'invalid_credentials'),
    } as never)
    renderWithProviders(<LoginForm />)

    await logIn('ana@example.test', 'senha-errada1')

    expect(await screen.findByRole('alert')).toHaveTextContent('E-mail ou senha incorretos.')
  })

  it('does not call Supabase while the e-mail is invalid', async () => {
    renderWithProviders(<LoginForm />)

    await logIn('ana', 'cookies2026')

    expect(await screen.findByText('Informe um e-mail válido.')).toBeInTheDocument()
    expect(signInWithPassword).not.toHaveBeenCalled()
  })
})
