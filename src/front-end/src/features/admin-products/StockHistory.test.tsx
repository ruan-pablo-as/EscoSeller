import { screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { fakeApi } from '../../test/fakeApi'
import { renderWithProviders } from '../../test/renderWithProviders'
import type { StockMovementEntry } from './adminProducts'
import { StockHistory } from './StockHistory'
import { redVelvet } from './testProducts'

vi.mock('../../lib/authClient', () => ({
  authClient: { getSession: vi.fn().mockResolvedValue({ data: { session: null }, error: null }) },
}))

const HISTORY = `GET /api/admin/products/${redVelvet.id}/stock-movements`

function movement(number: number, changes: Partial<StockMovementEntry> = {}): StockMovementEntry {
  return {
    id: `m${number}`,
    quantityChange: 1,
    reason: 'production',
    notes: null,
    createdAt: '2026-12-20T15:30:00.123456+00:00',
    ...changes,
  }
}

describe('StockHistory (ADM-04)', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('shows each movement with its reason, Brasília time, note and signed quantity', async () => {
    fakeApi({
      [HISTORY]: {
        status: 200,
        body: {
          items: [movement(1, { quantityChange: -2, reason: 'adjustment', notes: 'Quebrados' }), movement(2, { quantityChange: 24 })],
          totalCount: 2,
        },
      },
    })
    renderWithProviders(<StockHistory productId={redVelvet.id} />)

    const [recount, production] = await screen.findAllByRole('listitem')
    expect(recount).toHaveTextContent('Correção')
    expect(recount).toHaveTextContent('20/12/2026, 12:30')
    expect(recount).toHaveTextContent('Quebrados')
    expect(recount).toHaveTextContent('-2')
    expect(production).toHaveTextContent('Produção')
    expect(production).toHaveTextContent('+24')
  })

  it('loads the older movements on request', async () => {
    const firstPage = Array.from({ length: 20 }, (_, index) => movement(index + 1))
    const api = fakeApi({
      [HISTORY]: [
        { status: 200, body: { items: firstPage, totalCount: 21 } },
        { status: 200, body: { items: [movement(21, { reason: 'sale', quantityChange: -1 })], totalCount: 21 } },
      ],
    })
    renderWithProviders(<StockHistory productId={redVelvet.id} />)

    await userEvent.click(await screen.findByRole('button', { name: 'Mostrar mais' }))

    expect(await screen.findByText('Venda')).toBeInTheDocument()
    expect(api.calls.map((call) => call.path.split('?')[1])).toEqual(['page=1&pageSize=20', 'page=2&pageSize=20'])
    expect(screen.queryByRole('button', { name: 'Mostrar mais' })).not.toBeInTheDocument()
  })

  it('says when there is no movement yet', async () => {
    fakeApi({ [HISTORY]: { status: 200, body: { items: [], totalCount: 0 } } })
    renderWithProviders(<StockHistory productId={redVelvet.id} />)

    expect(await screen.findByText('Nenhuma movimentação ainda.')).toBeInTheDocument()
  })
})
