import { act, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { CONNECTION_DROP, fakeApi } from '../../test/fakeApi'
import { createTestQueryClient, renderWithProviders } from '../../test/renderWithProviders'
import { adminProductKeys } from './adminProducts'
import { StockPanel } from './StockPanel'
import { potCake, redVelvet } from './testProducts'
import { useAdminProduct } from './useAdminProduct'

vi.mock('../../lib/authClient', () => ({
  authClient: { getSession: vi.fn().mockResolvedValue({ data: { session: null }, error: null }) },
}))

const PRODUCT = `/api/admin/products/${redVelvet.id}`
const NO_HISTORY = { status: 200, body: { items: [], totalCount: 0 } }
const STOCK_CHANGED = { status: 409, body: { detail: 'Os dados mudaram depois que você abriu esta página.' } }

/** The panel fed by the product query, like on the product page, so the stock on screen follows the API. */
function ProductStock() {
  const product = useAdminProduct(redVelvet.id)
  return product.data ? <StockPanel product={product.data} /> : null
}

function countField() {
  return screen.findByLabelText('Quantas unidades estão livres para venda agora?')
}

function sentRecounts(api: { calls: { method: string; body: unknown }[] }) {
  return api.calls.filter((call) => call.method === 'POST').map((call) => call.body)
}

function waitForStockOnScreen(text: string) {
  return waitFor(() => expect(screen.getByText(/Estoque atual:/)).toHaveTextContent(text))
}

async function recount(quantity: string, notes = '') {
  await userEvent.type(await countField(), quantity)
  if (notes) {
    await userEvent.type(screen.getByLabelText('Observação (opcional)'), notes)
  }
  await userEvent.click(screen.getByRole('button', { name: 'Salvar contagem' }))
}

describe('StockPanel (ADM-04, RN-23)', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('sends the counted quantity with the stock the page showed, confirms it and shows the stock fetched again', async () => {
    const api = fakeApi({
      [`GET ${PRODUCT}`]: [{ status: 200, body: redVelvet }, { status: 200, body: { ...redVelvet, stockQuantity: 22 } }],
      [`GET ${PRODUCT}/stock-movements`]: NO_HISTORY,
      [`POST ${PRODUCT}/stock-adjustments`]: { status: 204 },
    })
    renderWithProviders(<ProductStock />)

    await recount('22', '2 quebrados')

    expect(await screen.findByText('Estoque atualizado para 22 unidades.')).toBeInTheDocument()
    await waitForStockOnScreen('Estoque atual: 22 unidades')
    expect(sentRecounts(api)).toEqual([{ countedQuantity: 22, expectedStockQuantity: 24, notes: '2 quebrados' }])
  })

  it('checks the count against the stock shown before counting, so a sale in the meantime is not undone (D-83)', async () => {
    const api = fakeApi({
      [`GET ${PRODUCT}`]: [{ status: 200, body: redVelvet }, { status: 200, body: { ...redVelvet, stockQuantity: 21 } }],
      [`GET ${PRODUCT}/stock-movements`]: NO_HISTORY,
      [`POST ${PRODUCT}/stock-adjustments`]: STOCK_CHANGED,
    })
    const queryClient = createTestQueryClient()
    renderWithProviders(<ProductStock />, { queryClient })
    await countField()

    // A sale while the owner counts. The page fetches the product again, as when the phone is unlocked.
    await act(() => queryClient.invalidateQueries({ queryKey: adminProductKeys.details(redVelvet.id) }))
    await waitForStockOnScreen('Estoque atual: 21 unidades')
    await recount('24')

    expect(await screen.findByText(/Nada foi salvo: o estoque mudou/)).toBeInTheDocument()
    expect(sentRecounts(api)).toEqual([{ countedQuantity: 24, expectedStockQuantity: 24, notes: '' }])
    expect(await countField()).toHaveValue('')
  })

  it('after a refusal, checks the next count against the stock fetched again (D-83)', async () => {
    const api = fakeApi({
      [`GET ${PRODUCT}`]: [{ status: 200, body: redVelvet }, { status: 200, body: { ...redVelvet, stockQuantity: 21 } }],
      [`GET ${PRODUCT}/stock-movements`]: NO_HISTORY,
      [`POST ${PRODUCT}/stock-adjustments`]: [STOCK_CHANGED, { status: 204 }],
    })
    renderWithProviders(<ProductStock />)

    await recount('22')
    await screen.findByText(/Nada foi salvo: o estoque mudou/)
    await recount('20')

    expect(await screen.findByText('Estoque atualizado para 20 unidades.')).toBeInTheDocument()
    expect(sentRecounts(api)).toEqual([
      { countedQuantity: 22, expectedStockQuantity: 24, notes: '' },
      { countedQuantity: 20, expectedStockQuantity: 21, notes: '' },
    ])
  })

  it('reminds not to write customer names in the note (RN-23)', async () => {
    fakeApi({ [`GET ${PRODUCT}`]: { status: 200, body: redVelvet }, [`GET ${PRODUCT}/stock-movements`]: NO_HISTORY })
    renderWithProviders(<ProductStock />)

    expect(await screen.findByLabelText('Observação (opcional)')).toHaveAccessibleDescription(
      'Ex.: 2 quebrados no transporte. Não escreva nome de cliente.',
    )
  })

  it('shows the rule of the API, such as a count equal to the stock', async () => {
    fakeApi({
      [`GET ${PRODUCT}`]: { status: 200, body: redVelvet },
      [`GET ${PRODUCT}/stock-movements`]: NO_HISTORY,
      [`POST ${PRODUCT}/stock-adjustments`]: { status: 400, body: { detail: 'O estoque já é 24.' } },
    })
    renderWithProviders(<ProductStock />)

    await recount('24')

    expect(await screen.findByRole('alert')).toHaveTextContent('O estoque já é 24.')
  })

  it('fetches the stock again, keeps the count and asks to check the stock when the connection drops', async () => {
    const api = fakeApi({
      [`GET ${PRODUCT}`]: { status: 200, body: redVelvet },
      [`GET ${PRODUCT}/stock-movements`]: NO_HISTORY,
      [`POST ${PRODUCT}/stock-adjustments`]: CONNECTION_DROP,
    })
    renderWithProviders(<ProductStock />)

    await recount('22')

    expect(await screen.findByText(/Não deu para confirmar se a contagem foi salva/)).toBeInTheDocument()
    expect(api.calls.filter((call) => call.method === 'GET' && call.path === PRODUCT)).toHaveLength(2)
    expect(await countField()).toHaveValue('22')
  })

  it('has no recount for a made-to-order product (RN-21)', async () => {
    fakeApi({ [`GET /api/admin/products/${potCake.id}/stock-movements`]: NO_HISTORY })
    renderWithProviders(<StockPanel product={potCake} />)

    expect(screen.getByText(/Sob encomenda: vende sem estoque/)).toBeInTheDocument()
    expect(screen.queryByRole('button', { name: 'Salvar contagem' })).not.toBeInTheDocument()
  })
})
