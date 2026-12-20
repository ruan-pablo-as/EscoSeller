import { screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { authClient } from '../../lib/authClient'
import { fakeSession, renderWithProviders } from '../../test/renderWithProviders'
import type { MyProfile } from './myProfile'
import { ProfileForm } from './ProfileForm'

vi.mock('../../lib/authClient', () => ({ authClient: { getSession: vi.fn() } }))

const savedProfile: MyProfile = {
  fullName: 'Ana Souza',
  email: 'ana@example.test',
  phone: '5541999998888',
  isOwner: false,
  isAwaitingLinkReview: false,
}

function apiAnswers(status: number, body: unknown) {
  const fetchMock = vi.fn().mockResolvedValue(new Response(JSON.stringify(body), { status }))
  vi.stubGlobal('fetch', fetchMock)
  return fetchMock
}

function renderForm() {
  renderWithProviders(<ProfileForm profile={savedProfile} />, { session: fakeSession() })
}

async function saveName(fullName: string) {
  const nameField = screen.getByLabelText('Nome completo')
  await userEvent.clear(nameField)
  await userEvent.type(nameField, fullName)
  await userEvent.click(screen.getByRole('button', { name: 'Salvar dados' }))
}

describe('ProfileForm (CLI-02)', () => {
  beforeEach(() => {
    vi.mocked(authClient.getSession).mockResolvedValue({ data: { session: fakeSession() }, error: null } as never)
  })

  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('starts with the saved name and the phone written the way people read it', () => {
    renderForm()

    expect(screen.getByLabelText('Nome completo')).toHaveValue('Ana Souza')
    expect(screen.getByLabelText('Telefone (WhatsApp)')).toHaveValue('(41) 99999-8888')
  })

  it('sends the name and phone and confirms that they were saved', async () => {
    const fetchMock = apiAnswers(200, { ...savedProfile, fullName: 'Ana Maria Souza' })
    renderForm()

    await saveName('Ana Maria Souza')

    expect(await screen.findByRole('status')).toHaveTextContent('Dados salvos.')
    const [, init] = fetchMock.mock.calls[0]
    expect(init.method).toBe('PUT')
    expect(JSON.parse(init.body)).toEqual({ fullName: 'Ana Maria Souza', phone: '(41) 99999-8888' })
  })

  it('shows the message of the API next to its field and moves the focus there', async () => {
    apiAnswers(400, { title: 'Confira os dados informados.', errors: { phone: ['Informe um telefone com DDD.'] } })
    renderForm()

    await saveName('Ana Maria Souza')

    expect(await screen.findByText('Informe um telefone com DDD.')).toBeInTheDocument()
    expect(screen.getByLabelText('Telefone (WhatsApp)')).toHaveFocus()
  })

  it('moves the focus to the first field when the API refuses more than one', async () => {
    apiAnswers(400, {
      title: 'Confira os dados informados.',
      errors: { fullName: ['Informe o seu nome.'], phone: ['Informe um telefone com DDD.'] },
    })
    renderForm()

    await saveName('Ana Maria Souza')

    expect(await screen.findByText('Informe um telefone com DDD.')).toBeInTheDocument()
    expect(screen.getByLabelText('Nome completo')).toHaveFocus()
  })

  it('shows a broken business rule that is not about a single field', async () => {
    apiAnswers(400, { title: 'Confira os dados informados.', detail: 'O nome tem caracteres inválidos.' })
    renderForm()

    await saveName('Ana Maria Souza')

    expect(await screen.findByRole('alert')).toHaveTextContent('O nome tem caracteres inválidos.')
  })

  it('asks to try again when the server fails', async () => {
    apiAnswers(503, {})
    renderForm()

    await saveName('Ana Maria Souza')

    expect(await screen.findByRole('alert')).toHaveTextContent('Não foi possível salvar agora.')
  })
})
