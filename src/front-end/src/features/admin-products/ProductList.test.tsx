import { screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { fakeApi } from '../../test/fakeApi'
import { renderWithProviders } from '../../test/renderWithProviders'
import { ProductList } from './ProductList'
import { nutellaBrownie, pistachioCookie, potCake, redVelvet, summaryOf } from './testProducts'

vi.mock('../../lib/authClient', () => ({
  authClient: { getSession: vi.fn().mockResolvedValue({ data: { session: null }, error: null }) },
}))

const LIST = 'GET /api/admin/products'

describe('ProductList (ADM-01)', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('shows each product with code, price, stock and status, linking to its page', async () => {
    fakeApi({ [LIST]: { status: 200, body: [summaryOf(redVelvet)] } })
    renderWithProviders(<ProductList />)

    const link = await screen.findByRole('link', { name: /Cookie Red Velvet/ })

    expect(link).toHaveAttribute('href', `/admin/products/${redVelvet.id}`)
    expect(link).toHaveTextContent('EC001 · R$ 12,50 · estoque: 24 unidades')
    expect(link).toHaveTextContent('À venda')
  })

  it('shows the cover of each product, or that it has no photo yet (ADM-02)', async () => {
    fakeApi({ [LIST]: { status: 200, body: [summaryOf(redVelvet), summaryOf(nutellaBrownie)] } })
    renderWithProviders(<ProductList />)

    const withCover = await screen.findByRole('link', { name: /Cookie Red Velvet/ })
    const withoutPhoto = screen.getByRole('link', { name: /Brownie de Nutella/ })

    expect(withCover.querySelector('img')).toHaveAttribute('src', redVelvet.coverImageUrl)
    expect(withoutPhoto.querySelector('img')).toBeNull()
    expect(withoutPhoto).toHaveTextContent('Sem foto')
  })

  it('shows "Sob encomenda" instead of the stock of a made-to-order product (RN-21)', async () => {
    fakeApi({ [LIST]: { status: 200, body: [summaryOf(potCake)] } })
    renderWithProviders(<ProductList />)

    const link = await screen.findByRole('link', { name: /Bolo de pote/ })

    expect(link).toHaveTextContent('Sob encomenda')
    expect(link).not.toHaveTextContent('estoque')
  })

  it('keeps the discontinued products in a closed section at the end', async () => {
    fakeApi({ [LIST]: { status: 200, body: [summaryOf(pistachioCookie), summaryOf(redVelvet)] } })
    renderWithProviders(<ProductList />)

    const section = await screen.findByRole('button', { name: 'Descontinuados (1)' })
    expect(screen.queryByRole('link', { name: /Cookie de Pistache/ })).not.toBeInTheDocument()

    await userEvent.click(section)

    expect(screen.getByRole('link', { name: /Cookie de Pistache/ })).toBeInTheDocument()
  })

  it('invites to add the first product while there is none', async () => {
    fakeApi({ [LIST]: { status: 200, body: [] } })
    renderWithProviders(<ProductList />)

    expect(await screen.findByText('Nenhum produto ainda')).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Novo produto' })).toHaveAttribute('href', '/admin/products/new')
  })

  it('offers to try again when the list does not load', async () => {
    fakeApi({ [LIST]: [{ status: 503 }, { status: 200, body: [summaryOf(redVelvet)] }] })
    renderWithProviders(<ProductList />)

    await userEvent.click(await screen.findByRole('button', { name: 'Tentar de novo' }))

    expect(await screen.findByRole('link', { name: /Cookie Red Velvet/ })).toBeInTheDocument()
  })
})
