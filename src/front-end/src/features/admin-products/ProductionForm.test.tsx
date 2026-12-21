import { screen, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { CONNECTION_DROP, fakeApi } from '../../test/fakeApi'
import { renderWithProviders } from '../../test/renderWithProviders'
import { ProductionForm } from './ProductionForm'
import { nutellaBrownie, pistachioCookie, potCake, redVelvet, summaryOf } from './testProducts'

vi.mock('../../lib/authClient', () => ({
  authClient: { getSession: vi.fn().mockResolvedValue({ data: { session: null }, error: null }) },
}))

const LIST = 'GET /api/admin/products'
const PRODUCTION = 'POST /api/admin/stock/production'
const ALL_PRODUCTS = { status: 200, body: [nutellaBrownie, potCake, pistachioCookie, redVelvet].map(summaryOf) }

async function typeQuantity(productName: string, quantity: string) {
  await userEvent.type(await screen.findByLabelText(productName), quantity)
}

function review() {
  return userEvent.click(screen.getByRole('button', { name: 'Revisar e lançar' }))
}

describe('ProductionForm (ADM-04, D-81)', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('lists only the products that take production, with the current stock', async () => {
    fakeApi({ [LIST]: ALL_PRODUCTS })
    renderWithProviders(<ProductionForm />)

    expect(await screen.findByLabelText('Cookie Red Velvet')).toHaveAccessibleDescription('Estoque atual: 24 unidades')
    expect(screen.getByLabelText('Brownie de Nutella')).toHaveAccessibleDescription('Rascunho · Estoque atual: 0 unidades')
    expect(screen.queryByLabelText('Bolo de pote')).not.toBeInTheDocument()
    expect(screen.queryByLabelText('Cookie de Pistache')).not.toBeInTheDocument()
  })

  it('shows a summary first and launches the typed quantities only after the confirmation', async () => {
    const api = fakeApi({ [LIST]: ALL_PRODUCTS, [PRODUCTION]: { status: 204 } })
    renderWithProviders(<ProductionForm />)

    await typeQuantity('Cookie Red Velvet', '24')
    await typeQuantity('Brownie de Nutella', '12')
    await review()
    const summary = screen.getByRole('dialog', { name: 'Lançar esta produção?' })
    expect(summary).toHaveTextContent('24 unidades de Cookie Red Velvet')
    expect(summary).toHaveTextContent('12 unidades de Brownie de Nutella')
    expect(summary).toHaveTextContent('Total: 36 unidades')
    expect(api.calls.some((call) => call.method === 'POST')).toBe(false)
    await userEvent.click(within(summary).getByRole('button', { name: 'Lançar no estoque' }))

    expect(await screen.findByText('Produção de 36 unidades lançada no estoque.')).toBeInTheDocument()
    expect(api.calls.find((call) => call.method === 'POST')?.body).toEqual({
      items: [
        { productId: nutellaBrownie.id, quantity: 12 },
        { productId: redVelvet.id, quantity: 24 },
      ],
    })
    expect(screen.getByLabelText('Cookie Red Velvet')).toHaveValue('')
  })

  it('keeps the quantities when the owner goes back to fix them', async () => {
    const api = fakeApi({ [LIST]: ALL_PRODUCTS })
    renderWithProviders(<ProductionForm />)

    await typeQuantity('Cookie Red Velvet', '240')
    await review()
    await userEvent.click(screen.getByRole('button', { name: 'Voltar e corrigir' }))

    expect(screen.getByLabelText('Cookie Red Velvet')).toHaveValue('240')
    expect(api.calls.some((call) => call.method === 'POST')).toBe(false)
  })

  it('asks for at least one quantity', async () => {
    fakeApi({ [LIST]: ALL_PRODUCTS })
    renderWithProviders(<ProductionForm />)

    await screen.findByLabelText('Cookie Red Velvet')
    await review()

    expect(screen.getByRole('alert')).toHaveTextContent('Informe quanto você produziu de pelo menos um produto.')
  })

  it('refuses more than 10.000 units of a product', async () => {
    fakeApi({ [LIST]: ALL_PRODUCTS })
    renderWithProviders(<ProductionForm />)

    await typeQuantity('Cookie Red Velvet', '20000')
    await review()

    expect(screen.getByText('Use no máximo 10.000 unidades.')).toBeInTheDocument()
    expect(screen.queryByRole('dialog')).not.toBeInTheDocument()
  })

  it('fetches the stock again and warns before launching again when the connection drops', async () => {
    const api = fakeApi({ [LIST]: ALL_PRODUCTS, [PRODUCTION]: CONNECTION_DROP })
    renderWithProviders(<ProductionForm />)

    await typeQuantity('Cookie Red Velvet', '24')
    await review()
    await userEvent.click(screen.getByRole('button', { name: 'Lançar no estoque' }))

    expect(await screen.findByText(/Não deu para confirmar se a produção foi lançada/)).toBeInTheDocument()
    expect(api.calls.filter((call) => call.method === 'GET')).toHaveLength(2)
    expect(screen.getByLabelText('Cookie Red Velvet')).toHaveValue('24')
  })

  it('blocks launching again while the stock cannot be fetched, so the same production does not go in twice', async () => {
    fakeApi({ [LIST]: [ALL_PRODUCTS, { status: 503 }, ALL_PRODUCTS], [PRODUCTION]: CONNECTION_DROP })
    renderWithProviders(<ProductionForm />)

    await typeQuantity('Cookie Red Velvet', '24')
    await review()
    await userEvent.click(screen.getByRole('button', { name: 'Lançar no estoque' }))

    expect(await screen.findByText(/Não deu para atualizar o estoque/)).toBeInTheDocument()
    expect(screen.getByRole('button', { name: 'Revisar e lançar' })).toBeDisabled()
    await userEvent.click(screen.getByRole('button', { name: 'Tentar de novo' }))
    expect(await screen.findByRole('button', { name: 'Revisar e lançar' })).toBeEnabled()
  })
})
