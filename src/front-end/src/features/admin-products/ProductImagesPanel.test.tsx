import { screen, within } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { type ApiCall, fakeApi } from '../../test/fakeApi'
import { renderWithProviders } from '../../test/renderWithProviders'
import type { ProductDetails, ProductImage } from './adminProducts'
import { ProductImagesPanel } from './ProductImagesPanel'
import { nutellaBrownie, redVelvet, redVelvetPhotos } from './testProducts'
import { refetchNewestVersion, useAdminProduct } from './useAdminProduct'

vi.mock('../../lib/authClient', () => ({
  authClient: { getSession: vi.fn().mockResolvedValue({ data: { session: null }, error: null } as never) },
}))

const PRODUCT = `/api/admin/products/${redVelvet.id}`
const [first, second, third] = redVelvetPhotos

/** The panel fed by the product query, like on the product page, so each answer shows on screen. */
function ProductPhotos({ productId = redVelvet.id }: { productId?: string }) {
  const product = useAdminProduct(productId)
  return product.data ? <ProductImagesPanel product={product.data} onReload={() => refetchNewestVersion(product)} /> : null
}

function withImages(images: ProductImage[], product: ProductDetails = redVelvet): ProductDetails {
  return { ...product, images, coverImageUrl: images[0]?.url ?? null }
}

function photoFile(name: string, sizeInBytes = 1000): File {
  const file = new File(['x'], name, { type: 'image/jpeg' })
  Object.defineProperty(file, 'size', { value: sizeInBytes })
  return file
}

async function choosePhotos(...files: File[]) {
  await screen.findByRole('button', { name: 'Enviar fotos' })
  const input = document.querySelector<HTMLInputElement>('input[type="file"]')
  if (!input) {
    throw new Error('The file input is missing.')
  }
  await userEvent.upload(input, files)
}

function sentCalls(calls: ApiCall[], method: string) {
  return calls.filter((call) => call.method === method)
}

describe('ProductImagesPanel (ADM-02)', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('shows the photos in order, the first one as the cover', async () => {
    fakeApi({ [`GET ${PRODUCT}`]: { status: 200, body: redVelvet } })
    renderWithProviders(<ProductPhotos />)

    const photos = await screen.findAllByRole('img')

    expect(photos.map((photo) => photo.getAttribute('alt'))).toEqual([
      'Cookie Red Velvet, foto 1',
      'Cookie Red Velvet, foto 2',
      'Cookie Red Velvet, foto 3',
    ])
    expect(within(screen.getAllByRole('listitem')[0]).getByText('Capa')).toBeInTheDocument()
    expect(screen.getByText('3 fotos de 6')).toBeInTheDocument()
  })

  it('sends the chosen photos one at a time and shows each one that arrived', async () => {
    const api = fakeApi({
      [`GET ${PRODUCT}`]: { status: 200, body: withImages([]) },
      [`POST ${PRODUCT}/images`]: [
        { status: 200, body: withImages([first]) },
        { status: 200, body: withImages([first, second]) },
      ],
    })
    renderWithProviders(<ProductPhotos />)

    await choosePhotos(photoFile('frente.jpg'), photoFile('recheio.jpg'))

    expect(await screen.findByText('2 fotos enviadas.')).toBeInTheDocument()
    expect(screen.getAllByRole('img')).toHaveLength(2)
    const uploads = sentCalls(api.calls, 'POST')
    expect(uploads.map((call) => (call.body as File).name)).toEqual(['frente.jpg', 'recheio.jpg'])
  })

  it('leaves out a photo over 5 MB and the ones past the limit, saying so', async () => {
    const fivePhotos = [first, second, third, first, second].map((photo, index) => ({ ...photo, id: `foto-${index}` }))
    const api = fakeApi({
      [`GET ${PRODUCT}`]: { status: 200, body: withImages(fivePhotos) },
      [`POST ${PRODUCT}/images`]: { status: 200, body: withImages([...fivePhotos, { ...third, id: 'foto-5' }]) },
    })
    renderWithProviders(<ProductPhotos />)

    await choosePhotos(photoFile('enorme.jpg', 6 * 1024 * 1024), photoFile('boa.jpg'), photoFile('sobrando.jpg'))

    expect(
      await screen.findByText(
        '1 foto enviada. "enorme.jpg" passa de 5 MB e ficou de fora. Só cabia mais 1 foto: 1 ficou de fora.',
      ),
    ).toBeInTheDocument()
    expect(sentCalls(api.calls, 'POST').map((call) => (call.body as File).name)).toEqual(['boa.jpg'])
    expect(screen.getByRole('button', { name: 'Enviar fotos' })).toBeDisabled()
  })

  it('stops at a photo that fails, saying how many arrived before it', async () => {
    const notAPhoto = 'Não deu para abrir a foto. Envie um arquivo JPG, PNG ou WebP.'
    const api = fakeApi({
      [`GET ${PRODUCT}`]: { status: 200, body: withImages([]) },
      [`POST ${PRODUCT}/images`]: [
        { status: 200, body: withImages([first]) },
        { status: 400, body: { status: 400, detail: notAPhoto } },
      ],
    })
    renderWithProviders(<ProductPhotos />)

    await choosePhotos(photoFile('frente.jpg'), photoFile('estranha.jpg'), photoFile('recheio.jpg'))

    expect(await screen.findByText(`1 foto enviada. ${notAPhoto}`)).toBeInTheDocument()
    expect(sentCalls(api.calls, 'POST')).toHaveLength(2)
  })

  it('makes a photo the cover by moving it to the front', async () => {
    const api = fakeApi({
      [`GET ${PRODUCT}`]: { status: 200, body: redVelvet },
      [`PUT ${PRODUCT}/images`]: { status: 200, body: withImages([third, first, second]) },
    })
    renderWithProviders(<ProductPhotos />)

    await userEvent.click(await screen.findByRole('button', { name: 'Usar a foto 3 como capa' }))

    expect(await screen.findByText('A foto 3 agora é a capa.')).toBeInTheDocument()
    expect(sentCalls(api.calls, 'PUT')[0].body).toEqual({ imageIds: [third.id, first.id, second.id] })
    expect(screen.getAllByRole('img')[0]).toHaveAttribute('src', third.url)
  })

  it('moves a photo one place forward', async () => {
    const api = fakeApi({
      [`GET ${PRODUCT}`]: { status: 200, body: redVelvet },
      [`PUT ${PRODUCT}/images`]: { status: 200, body: withImages([second, first, third]) },
    })
    renderWithProviders(<ProductPhotos />)

    await userEvent.click(await screen.findByRole('button', { name: 'Mover a foto 1 para depois' }))

    expect(await screen.findByText('Ordem das fotos salva.')).toBeInTheDocument()
    expect(sentCalls(api.calls, 'PUT')[0].body).toEqual({ imageIds: [second.id, first.id, third.id] })
  })

  it('deletes a photo only after the owner confirms', async () => {
    const api = fakeApi({
      [`GET ${PRODUCT}`]: { status: 200, body: redVelvet },
      [`DELETE ${PRODUCT}/images/${second.id}`]: { status: 200, body: withImages([first, third]) },
    })
    renderWithProviders(<ProductPhotos />)

    await userEvent.click(await screen.findByRole('button', { name: 'Excluir a foto 2' }))
    const dialog = await screen.findByRole('alertdialog', { name: 'Excluir a foto 2?' })
    await userEvent.click(within(dialog).getByRole('button', { name: 'Excluir foto' }))

    expect(await screen.findByText('Foto excluída.')).toBeInTheDocument()
    expect(sentCalls(api.calls, 'DELETE')).toHaveLength(1)
    expect(screen.getAllByRole('img')).toHaveLength(2)
  })

  it('explains why the only photo of a product on the storefront stays', async () => {
    const rule = 'O produto aparece na vitrine e precisa de ao menos uma foto. Envie outra antes de excluir esta.'
    fakeApi({
      [`GET ${PRODUCT}`]: { status: 200, body: withImages([first]) },
      [`DELETE ${PRODUCT}/images/${first.id}`]: { status: 400, body: { detail: rule } },
    })
    renderWithProviders(<ProductPhotos />)

    await userEvent.click(await screen.findByRole('button', { name: 'Excluir a foto 1' }))
    await userEvent.click(within(await screen.findByRole('alertdialog')).getByRole('button', { name: 'Excluir foto' }))

    expect(await screen.findByText(rule)).toBeInTheDocument()
    expect(screen.getAllByRole('img')).toHaveLength(1)
  })

  it('offers to reload when the photos changed on another screen', async () => {
    const changedOnThePhone = withImages([first, second, third, { ...first, id: 'foto-do-celular' }])
    fakeApi({
      [`GET ${PRODUCT}`]: [{ status: 200, body: redVelvet }, { status: 200, body: changedOnThePhone }],
      [`PUT ${PRODUCT}/images`]: { status: 409, body: { detail: 'Os dados mudaram depois que você abriu esta página.' } },
    })
    renderWithProviders(<ProductPhotos />)

    await userEvent.click(await screen.findByRole('button', { name: 'Usar a foto 2 como capa' }))
    await userEvent.click(await screen.findByRole('button', { name: 'Recarregar dados' }))

    expect(await screen.findByText('4 fotos de 6')).toBeInTheDocument()
    expect(screen.queryByText(/Os dados mudaram/)).not.toBeInTheDocument()
  })

  it('says the product needs a photo before it shows on the storefront', async () => {
    fakeApi({ [`GET /api/admin/products/${nutellaBrownie.id}`]: { status: 200, body: nutellaBrownie } })
    renderWithProviders(<ProductPhotos productId={nutellaBrownie.id} />)

    expect(await screen.findByText('Nenhuma foto ainda. O produto só aparece na vitrine com ao menos uma.')).toBeInTheDocument()
    expect(screen.getByText('0 fotos de 6')).toBeInTheDocument()
  })
})
