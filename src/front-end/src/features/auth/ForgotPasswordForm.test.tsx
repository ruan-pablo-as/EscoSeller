import { AuthApiError } from '@supabase/auth-js'
import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { beforeEach, describe, expect, it, vi } from 'vitest'
import { authClient } from '../../lib/authClient'
import { ForgotPasswordForm } from './ForgotPasswordForm'

vi.mock('../../lib/authClient', () => ({ authClient: { resetPasswordForEmail: vi.fn() } }))
const resetPasswordForEmail = vi.mocked(authClient.resetPasswordForEmail)

const LINK_SENT = 'Se existir uma conta com esse e-mail, enviamos um link'

async function askForALink(email: string) {
  await userEvent.type(screen.getByLabelText('E-mail da conta'), email)
  await userEvent.click(screen.getByRole('button', { name: 'Enviar link' }))
}

describe('ForgotPasswordForm', () => {
  beforeEach(() => {
    resetPasswordForEmail.mockReset()
  })

  it('gives the same answer whether or not the e-mail has an account', async () => {
    resetPasswordForEmail.mockResolvedValue({ data: {}, error: null })
    render(<ForgotPasswordForm />)

    await askForALink('ana@example.test')

    expect(resetPasswordForEmail).toHaveBeenCalledWith('ana@example.test')
    expect(await screen.findByRole('status')).toHaveTextContent(LINK_SENT)
  })

  it('hides the e-mail limit, which Supabase applies only to e-mails that have an account', async () => {
    resetPasswordForEmail.mockResolvedValue({
      data: null,
      error: new AuthApiError('For security purposes, you can only request this after 60 seconds.', 429, 'over_email_send_rate_limit'),
    })
    render(<ForgotPasswordForm />)

    await askForALink('ana@example.test')

    expect(await screen.findByRole('status')).toHaveTextContent(LINK_SENT)
  })

  it('explains other errors in Portuguese', async () => {
    resetPasswordForEmail.mockResolvedValue({
      data: null,
      error: new AuthApiError('Too many requests', 429, 'over_request_rate_limit'),
    })
    render(<ForgotPasswordForm />)

    await askForALink('ana@example.test')

    expect(await screen.findByRole('alert')).toHaveTextContent('Muitas tentativas.')
  })
})
