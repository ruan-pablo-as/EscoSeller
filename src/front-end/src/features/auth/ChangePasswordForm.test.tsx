import { AuthApiError } from '@supabase/auth-js'
import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { beforeEach, describe, expect, it, vi } from 'vitest'
import { authClient } from '../../lib/authClient'
import { ChangePasswordForm } from './ChangePasswordForm'

vi.mock('../../lib/authClient', () => ({ authClient: { updateUser: vi.fn() } }))
const updateUser = vi.mocked(authClient.updateUser)

async function changePassword(currentPassword: string, newPassword: string) {
  await userEvent.type(screen.getByLabelText('Senha atual'), currentPassword)
  await userEvent.type(screen.getByLabelText('Nova senha'), newPassword)
  await userEvent.type(screen.getByLabelText('Repita a nova senha'), newPassword)
  await userEvent.click(screen.getByRole('button', { name: 'Alterar senha' }))
}

describe('ChangePasswordForm', () => {
  beforeEach(() => {
    updateUser.mockReset()
  })

  it('sends the current password with the new one, so the server can check it', async () => {
    updateUser.mockResolvedValue({ data: {}, error: null } as never)
    render(<ChangePasswordForm />)

    await changePassword('cookies2026', 'biscoito2027')

    expect(updateUser).toHaveBeenCalledWith({ password: 'biscoito2027', current_password: 'cookies2026' })
    expect(await screen.findByRole('status')).toHaveTextContent('Senha alterada.')
  })

  it('points to the current password field when the server says it is wrong', async () => {
    updateUser.mockResolvedValue({
      data: {},
      error: new AuthApiError('Current password required when setting new password.', 400, 'current_password_invalid'),
    } as never)
    render(<ChangePasswordForm />)

    await changePassword('senha-errada1', 'biscoito2027')

    expect(await screen.findByText('A senha atual está incorreta.')).toBeInTheDocument()
    expect(screen.getByLabelText('Senha atual')).toHaveFocus()
    expect(screen.queryByText('Senha alterada.')).not.toBeInTheDocument()
  })
})
