import { screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { CONNECTION_DROP, fakeApi } from '../../test/fakeApi'
import { renderWithProviders } from '../../test/renderWithProviders'
import { NewProductForm } from './NewProductForm'
import { ProductNoticeAlert } from './ProductNoticeAlert'
import { redVelvet } from './testProducts'

vi.mock('../../lib/authClient', () => ({
  authClient: { getSession: vi.fn().mockResolvedValue({ data: { session: null }, error: null }) },
}))

const CREATE = 'POST /api/admin/products'

function renderNewProductPage() {
  return renderWithProviders(null, {
    path: '/admin/products/new',
    routes: [
      { path: '/admin/products/new', element: <NewProductForm /> },
      { path: '/admin/products/:productId', element: <ProductNoticeAlert /> },
    ],
  })
}

async function fillValidProduct() {
  await userEvent.type(screen.getByLabelText('Nome'), 'Cookie Red Velvet')
  await userEvent.type(screen.getByLabelText('Preço'), '12,5')
}

describe('NewProductForm (ADM-01)', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('creates the draft with the typed data and opens its page with a notice', async () => {
    const api = fakeApi({ [CREATE]: { status: 201, body: redVelvet } })
    const { router } = renderNewProductPage()

    await fillValidProduct()
    await userEvent.click(screen.getByRole('checkbox', { name: 'Sob encomenda' }))
    await userEvent.click(screen.getByRole('button', { name: 'Criar rascunho' }))

    expect(await screen.findByRole('status')).toHaveTextContent('Produto criado como rascunho.')
    expect(router.state.location.pathname).toBe(`/admin/products/${redVelvet.id}`)
    expect(api.calls[0]).toEqual({
      method: 'POST',
      path: '/api/admin/products',
      body: { name: 'Cookie Red Velvet', description: '', unitPrice: 12.5, isMadeToOrder: true },
    })
  })

  it('checks the required fields before sending anything', async () => {
    const api = fakeApi({})
    renderNewProductPage()

    await userEvent.click(screen.getByRole('button', { name: 'Criar rascunho' }))

    expect(await screen.findByText('Informe o nome do produto.')).toBeInTheDocument()
    expect(screen.getByText('Informe o preço.')).toBeInTheDocument()
    expect(api.calls).toHaveLength(0)
  })

  it('shows the message of the API next to its field and moves the focus there', async () => {
    fakeApi({ [CREATE]: { status: 400, body: { title: 'Confira os dados informados.', errors: { name: ['O nome tem caracteres inválidos.'] } } } })
    renderNewProductPage()

    await fillValidProduct()
    await userEvent.click(screen.getByRole('button', { name: 'Criar rascunho' }))

    expect(await screen.findByText('O nome tem caracteres inválidos.')).toBeInTheDocument()
    expect(screen.getByLabelText('Nome')).toHaveFocus()
  })

  it('asks to check the list before trying again when the connection drops', async () => {
    fakeApi({ [CREATE]: CONNECTION_DROP })
    renderNewProductPage()

    await fillValidProduct()
    await userEvent.click(screen.getByRole('button', { name: 'Criar rascunho' }))

    expect(await screen.findByRole('alert')).toHaveTextContent('Confira na lista de produtos se ele foi criado')
  })
})
