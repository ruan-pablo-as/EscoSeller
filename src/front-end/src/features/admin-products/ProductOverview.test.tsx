import { screen, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { CONNECTION_DROP, fakeApi } from '../../test/fakeApi'
import { renderWithProviders } from '../../test/renderWithProviders'
import { ProductOverview } from './ProductOverview'
import { redVelvet } from './testProducts'

vi.mock('../../lib/authClient', () => ({
  authClient: { getSession: vi.fn().mockResolvedValue({ data: { session: null }, error: null }) },
}))

const PRODUCT = `/api/admin/products/${redVelvet.id}`
const NO_HISTORY = { status: 200, body: { items: [], totalCount: 0 } }

describe('ProductOverview', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('shows the product with its status, stock, data and removal', async () => {
    fakeApi({
      [`GET ${PRODUCT}`]: { status: 200, body: redVelvet },
      [`GET ${PRODUCT}/stock-movements`]: NO_HISTORY,
    })
    renderWithProviders(<ProductOverview productId={redVelvet.id} />)

    expect(await screen.findByRole('heading', { level: 1, name: 'Cookie Red Velvet' })).toBeInTheDocument()
    expect(screen.getByText('EC001 · R$ 12,50')).toBeInTheDocument()
    const sections = screen.getAllByRole('heading', { level: 2 }).map((heading) => heading.textContent)
    expect(sections).toEqual(['Status', 'Fotos', 'Estoque', 'Dados do produto', 'Excluir'])
  })

  it('says when the product does not exist, e.g. after a deletion', async () => {
    fakeApi({ [`GET ${PRODUCT}`]: { status: 404 } })
    renderWithProviders(<ProductOverview productId={redVelvet.id} />)

    expect(await screen.findByRole('heading', { level: 1, name: 'Produto não encontrado' })).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Produtos' })).toHaveAttribute('href', '/admin/products')
  })

  it('shows that the product is gone when the connection dropped after deleting it', async () => {
    fakeApi({
      [`GET ${PRODUCT}`]: [{ status: 200, body: redVelvet }, { status: 404 }],
      [`GET ${PRODUCT}/stock-movements`]: NO_HISTORY,
      [`DELETE ${PRODUCT}`]: CONNECTION_DROP,
    })
    renderWithProviders(<ProductOverview productId={redVelvet.id} />)

    await userEvent.click(await screen.findByRole('button', { name: 'Excluir produto' }))
    await userEvent.click(within(screen.getByRole('alertdialog')).getByRole('button', { name: 'Excluir' }))

    expect(await screen.findByRole('heading', { level: 1, name: 'Produto não encontrado' })).toBeInTheDocument()
  })
})
