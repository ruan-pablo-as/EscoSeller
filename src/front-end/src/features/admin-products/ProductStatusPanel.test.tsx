import { screen, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { fakeApi } from '../../test/fakeApi'
import { renderWithProviders } from '../../test/renderWithProviders'
import type { ProductDetails } from './adminProducts'
import { ProductStatusPanel } from './ProductStatusPanel'
import { nutellaBrownie, pistachioCookie, redVelvet, redVelvetPhotos, VERSION_1, VERSION_2 } from './testProducts'

const draftWithPhotos: ProductDetails = { ...nutellaBrownie, images: redVelvetPhotos }

vi.mock('../../lib/authClient', () => ({
  authClient: { getSession: vi.fn().mockResolvedValue({ data: { session: null }, error: null }) },
}))

function statusPath(product: ProductDetails) {
  return `PUT /api/admin/products/${product.id}/status`
}

function renderPanel(product: ProductDetails, onReload = vi.fn().mockResolvedValue(product)) {
  renderWithProviders(<ProductStatusPanel product={product} onReload={onReload} />)
  return { onReload }
}

describe('ProductStatusPanel (ADM-03, RN-01)', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('publishes a draft, sending the version of the page', async () => {
    const api = fakeApi({ [statusPath(draftWithPhotos)]: { status: 200, body: { ...draftWithPhotos, status: 'active', updatedAt: VERSION_2 } } })
    renderPanel(draftWithPhotos)

    await userEvent.click(screen.getByRole('button', { name: 'Publicar na vitrine' }))

    expect(await screen.findByRole('status')).toHaveTextContent('Publicado: já aparece para os clientes.')
    expect(api.calls[0].body).toEqual({ status: 'active', expectedUpdatedAt: VERSION_1 })
  })

  it('keeps a draft without photos off the storefront, saying why (RN-01)', () => {
    renderPanel(nutellaBrownie)

    expect(screen.getByRole('button', { name: 'Publicar na vitrine' })).toBeDisabled()
    expect(screen.getByText('Envie ao menos uma foto para mostrar o produto na vitrine.')).toBeInTheDocument()
  })

  it('offers pause and discontinue to a product on sale, and never a way back to draft', () => {
    renderPanel(redVelvet)

    expect(screen.getByRole('button', { name: 'Pausar' })).toBeInTheDocument()
    expect(screen.getByRole('button', { name: 'Descontinuar' })).toBeInTheDocument()
    expect(screen.queryByRole('button', { name: /Rascunho|Publicar/ })).not.toBeInTheDocument()
  })

  it('asks before reactivating a discontinued product (D-79)', async () => {
    const api = fakeApi({ [statusPath(pistachioCookie)]: { status: 200, body: { ...pistachioCookie, status: 'active', updatedAt: VERSION_2 } } })
    renderPanel(pistachioCookie)

    await userEvent.click(screen.getByRole('button', { name: 'Reativar' }))
    const dialog = screen.getByRole('dialog', { name: 'Reativar "Cookie de Pistache"?' })
    expect(api.calls).toHaveLength(0)
    await userEvent.click(within(dialog).getByRole('button', { name: 'Reativar' }))

    expect(await screen.findByText('Produto reativado: voltou para a vitrine.')).toBeInTheDocument()
    expect(api.calls[0].body).toEqual({ status: 'active', expectedUpdatedAt: VERSION_1 })
  })

  it('offers to reload when the page is out of date', async () => {
    fakeApi({ [statusPath(redVelvet)]: { status: 409, body: { detail: 'Os dados mudaram depois que você abriu esta página.' } } })
    const { onReload } = renderPanel(redVelvet)

    await userEvent.click(screen.getByRole('button', { name: 'Pausar' }))
    expect(await screen.findByText('Os dados mudaram depois que você abriu esta página.')).toBeInTheDocument()
    await userEvent.click(screen.getByRole('button', { name: 'Recarregar dados' }))

    expect(onReload).toHaveBeenCalledOnce()
    expect(screen.queryByRole('button', { name: 'Recarregar dados' })).not.toBeInTheDocument()
  })

  it('keeps the warning when reloading does not work', async () => {
    fakeApi({ [statusPath(redVelvet)]: { status: 409, body: { detail: 'Os dados mudaram depois que você abriu esta página.' } } })
    renderPanel(redVelvet, vi.fn().mockResolvedValue(undefined))

    await userEvent.click(screen.getByRole('button', { name: 'Pausar' }))
    await userEvent.click(await screen.findByRole('button', { name: 'Recarregar dados' }))

    expect(await screen.findByText('Não foi possível recarregar agora. Tente de novo.')).toBeInTheDocument()
    expect(screen.getByRole('button', { name: 'Recarregar dados' })).toBeInTheDocument()
  })
})
