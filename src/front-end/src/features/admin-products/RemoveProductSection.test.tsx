import { screen, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { fakeApi } from '../../test/fakeApi'
import { renderWithProviders } from '../../test/renderWithProviders'
import type { ProductDetails } from './adminProducts'
import { ProductNoticeAlert } from './ProductNoticeAlert'
import { RemoveProductSection } from './RemoveProductSection'
import { pistachioCookie, redVelvet } from './testProducts'

vi.mock('../../lib/authClient', () => ({
  authClient: { getSession: vi.fn().mockResolvedValue({ data: { session: null }, error: null }) },
}))

const DELETE = `DELETE /api/admin/products/${redVelvet.id}`

function renderSection(product: ProductDetails) {
  return renderWithProviders(null, {
    path: `/admin/products/${product.id}`,
    routes: [
      { path: '/admin/products', element: <ProductNoticeAlert /> },
      { path: '/admin/products/:productId', element: <RemoveProductSection product={product} /> },
    ],
  })
}

async function confirmDeletion() {
  await userEvent.click(screen.getByRole('button', { name: 'Excluir produto' }))
  const dialog = screen.getByRole('alertdialog', { name: 'Excluir "Cookie Red Velvet"?' })
  await userEvent.click(within(dialog).getByRole('button', { name: 'Excluir' }))
}

describe('RemoveProductSection (ADM-05, RN-03)', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('deletes a product never sold after the confirmation and goes back to the list with a notice', async () => {
    const api = fakeApi({ [DELETE]: { status: 200, body: { outcome: 'deleted' } } })
    const { router } = renderSection(redVelvet)

    await confirmDeletion()

    expect(await screen.findByRole('status')).toHaveTextContent('Produto excluído.')
    expect(router.state.location.pathname).toBe('/admin/products')
    expect(api.calls).toEqual([{ method: 'DELETE', path: `/api/admin/products/${redVelvet.id}`, body: undefined }])
  })

  it('sends nothing when the owner goes back in the confirmation', async () => {
    const api = fakeApi({})
    renderSection(redVelvet)

    await userEvent.click(screen.getByRole('button', { name: 'Excluir produto' }))
    await userEvent.click(screen.getByRole('button', { name: 'Voltar' }))

    expect(screen.queryByRole('alertdialog')).not.toBeInTheDocument()
    expect(api.calls).toHaveLength(0)
  })

  it('explains that a product already sold cannot be deleted', () => {
    renderSection(pistachioCookie)

    expect(screen.getByText(/Ele já foi vendido, então não pode ser excluído/)).toBeInTheDocument()
    expect(screen.queryByRole('button', { name: 'Excluir produto' })).not.toBeInTheDocument()
  })

  it('warns when the product was sold in the meantime and got discontinued instead', async () => {
    fakeApi({ [DELETE]: { status: 200, body: { outcome: 'discontinued' } } })
    renderSection(redVelvet)

    await confirmDeletion()

    expect(await screen.findByText(/ficou descontinuado em vez de excluído/)).toBeInTheDocument()
  })
})
