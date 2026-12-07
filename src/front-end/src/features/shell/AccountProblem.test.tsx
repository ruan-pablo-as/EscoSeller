import { screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { beforeEach, describe, expect, it, vi } from 'vitest'
import { ApiError } from '../../lib/apiClient'
import { authClient } from '../../lib/authClient'
import { fakeSession, renderWithProviders } from '../../test/renderWithProviders'
import { AccountProblem } from './AccountProblem'

vi.mock('../../lib/authClient', () => ({ authClient: { signOut: vi.fn() } }))
const signOut = vi.mocked(authClient.signOut)

function showProblem(error: Error, onRetry = vi.fn()) {
  const routes = [
    { path: '/account', element: <AccountProblem error={error} onRetry={onRetry} /> },
    { path: '/login', element: <p>Página de login</p> },
    { path: '/', element: <p>Página inicial</p> },
  ]
  return renderWithProviders(null, { routes, path: '/account', session: fakeSession() })
}

describe('AccountProblem', () => {
  beforeEach(() => {
    signOut.mockReset().mockResolvedValue({ error: null })
  })

  it('asks to log in again when the API refuses the login (401)', async () => {
    const { queryClient } = showProblem(new ApiError(401, {}))
    queryClient.setQueryData(['answer-of-the-old-login'], 'dados')

    expect(screen.getByRole('status')).toHaveTextContent('Sua sessão expirou.')
    await userEvent.click(screen.getByRole('button', { name: 'Entrar de novo' }))

    expect(await screen.findByText('Página de login')).toBeInTheDocument()
    expect(signOut).toHaveBeenCalledWith({ scope: 'local' })
    expect(queryClient.getQueryData(['answer-of-the-old-login'])).toBeUndefined()
  })

  it.each([403, 404])('explains that the account is not ready yet (%i) and lets the person leave', async (status) => {
    showProblem(new ApiError(status, {}))

    expect(screen.getByRole('status')).toHaveTextContent('Sua conta ainda não está pronta para comprar.')
    await userEvent.click(screen.getByRole('button', { name: 'Sair' }))

    expect(await screen.findByText('Página inicial')).toBeInTheDocument()
    expect(signOut).toHaveBeenCalledWith({ scope: 'local' })
  })

  it('offers to try again for any other error, e.g. the server waking up', async () => {
    const onRetry = vi.fn()
    showProblem(new TypeError('Failed to fetch'), onRetry)

    expect(screen.getByRole('alert')).toHaveTextContent('Não foi possível falar com o servidor.')
    await userEvent.click(screen.getByRole('button', { name: 'Tentar de novo' }))

    expect(onRetry).toHaveBeenCalledOnce()
    expect(signOut).not.toHaveBeenCalled()
  })
})
