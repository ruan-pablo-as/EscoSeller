import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { beforeEach, describe, expect, it, vi } from 'vitest'
import { authClient } from '../../lib/authClient'
import { SignUpForm } from './SignUpForm'

vi.mock('../../lib/authClient', () => ({ authClient: { signUp: vi.fn() } }))
const signUp = vi.mocked(authClient.signUp)

async function fillAndSubmit(phone: string) {
  await userEvent.type(screen.getByLabelText('Nome completo'), 'Ana Souza')
  await userEvent.type(screen.getByLabelText('Telefone (WhatsApp)'), phone)
  await userEvent.type(screen.getByLabelText('E-mail'), 'ana@example.test')
  await userEvent.type(screen.getByLabelText('Senha'), 'cookies2026')
  await userEvent.type(screen.getByLabelText('Repita a senha'), 'cookies2026')
  await userEvent.click(screen.getByRole('button', { name: 'Criar conta' }))
}

describe('SignUpForm', () => {
  beforeEach(() => {
    signUp.mockReset()
  })

  it('sends name and phone in the login metadata, which the database uses to create the customer', async () => {
    signUp.mockResolvedValue({ data: {}, error: null } as never)
    render(<SignUpForm />)

    await fillAndSubmit('(41) 99999-8888')

    expect(signUp).toHaveBeenCalledWith({
      email: 'ana@example.test',
      password: 'cookies2026',
      options: { data: { full_name: 'Ana Souza', phone: '5541999998888' } },
    })
  })

  it('asks to check the e-mail, including the spam folder', async () => {
    signUp.mockResolvedValue({ data: {}, error: null } as never)
    render(<SignUpForm />)

    await fillAndSubmit('(41) 99999-8888')

    expect(await screen.findByRole('status')).toHaveTextContent('procure no spam')
  })

  it('says what the personal data is used for, before the account is created (LGPD)', () => {
    render(<SignUpForm />)

    expect(screen.getByText(/Seu nome, telefone e e-mail ficam só com a .+, para os pedidos e a cobrança\./)).toBeInTheDocument()
  })

  it('requires a phone with area code (CLI-01)', async () => {
    render(<SignUpForm />)

    await fillAndSubmit('99999-8888')

    expect(await screen.findByText('Informe um telefone com DDD.')).toBeInTheDocument()
    expect(signUp).not.toHaveBeenCalled()
  })
})
