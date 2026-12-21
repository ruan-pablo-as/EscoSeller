import { act, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { type ApiCall, type FakeAnswer, fakeApi } from '../../test/fakeApi'
import { createTestQueryClient, renderWithProviders } from '../../test/renderWithProviders'
import { adminProductKeys, type ProductDetails, type UpdateProductRequest } from './adminProducts'
import { EditProductForm } from './EditProductForm'
import { redVelvet, VERSION_1, VERSION_2 } from './testProducts'
import { refetchNewestVersion, useAdminProduct } from './useAdminProduct'

vi.mock('../../lib/authClient', () => ({
  authClient: { getSession: vi.fn().mockResolvedValue({ data: { session: null }, error: null }) },
}))

const PRODUCT = `/api/admin/products/${redVelvet.id}`
const OUT_OF_DATE = {
  status: 409,
  body: { detail: 'Os dados mudaram depois que você abriu esta página. Recarregue e confira antes de salvar.' },
}

/**
 * The form fed by the cache, like on the product page, so a test can make a newer version arrive. The version on
 * the screen tells the test when it arrived.
 */
function ProductPageForm() {
  const product = useAdminProduct(redVelvet.id)
  if (!product.data) {
    return null
  }
  return (
    <>
      <p>Versão na página: {product.data.updatedAt}</p>
      <EditProductForm product={product.data} onReload={() => refetchNewestVersion(product)} />
    </>
  )
}

/** Answers a save like the API: the sent data, with a new version. */
function savedWithNewVersion(call: ApiCall): FakeAnswer {
  const { name, description, unitPrice, isMadeToOrder } = call.body as UpdateProductRequest
  return { status: 200, body: { ...redVelvet, name, description, unitPrice, isMadeToOrder, updatedAt: VERSION_2 } }
}

function renderForm() {
  const queryClient = createTestQueryClient()
  // The page has just loaded the product: nothing is fetched again until a test asks for it.
  queryClient.setQueryDefaults(adminProductKeys.all, { staleTime: Infinity })
  queryClient.setQueryData(adminProductKeys.details(redVelvet.id), redVelvet)
  renderWithProviders(<ProductPageForm />, { queryClient })

  async function newerVersionArrives(changes: Partial<ProductDetails>) {
    act(() => {
      queryClient.setQueryData(adminProductKeys.details(redVelvet.id), { ...redVelvet, ...changes, updatedAt: VERSION_2 })
    })
    await screen.findByText(`Versão na página: ${VERSION_2}`)
  }
  return { newerVersionArrives }
}

async function typeName(name: string) {
  await userEvent.clear(screen.getByLabelText('Nome'))
  await userEvent.type(screen.getByLabelText('Nome'), name)
}

function savedBodies(api: { calls: ApiCall[] }) {
  return api.calls.filter((call) => call.method === 'PUT').map((call) => call.body)
}

function saveData() {
  return userEvent.click(screen.getByRole('button', { name: 'Salvar dados' }))
}

describe('EditProductForm (ADM-01, D-82)', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
  })

  it('sends the typed data with the version of the page, exactly as it came', async () => {
    const api = fakeApi({ [`PUT ${PRODUCT}`]: savedWithNewVersion })
    renderForm()

    await typeName('Cookie Red Velvet Especial')
    await saveData()

    expect(await screen.findByRole('status')).toHaveTextContent('Dados salvos.')
    expect(savedBodies(api)[0]).toEqual({
      name: 'Cookie Red Velvet Especial',
      description: 'Massa vermelha com gotas de chocolate branco',
      unitPrice: 12.5,
      isMadeToOrder: false,
      expectedUpdatedAt: VERSION_1,
    })
  })

  it('sends the version of the last save on the next save', async () => {
    const api = fakeApi({ [`PUT ${PRODUCT}`]: savedWithNewVersion })
    renderForm()

    await saveData()
    await screen.findByRole('status')
    await saveData()

    expect(savedBodies(api)[1]).toMatchObject({ expectedUpdatedAt: VERSION_2 })
  })

  it('after a refusal for being out of date, reloading shows the newest data and saves with its version', async () => {
    const api = fakeApi({
      [`PUT ${PRODUCT}`]: [OUT_OF_DATE, savedWithNewVersion],
      [`GET ${PRODUCT}`]: { status: 200, body: { ...redVelvet, unitPrice: 14, updatedAt: VERSION_2 } },
    })
    renderForm()

    await typeName('Nome digitado')
    await saveData()
    expect(await screen.findByText(/Os dados mudaram depois que você abriu esta página/)).toBeInTheDocument()
    await userEvent.click(screen.getByRole('button', { name: 'Recarregar dados' }))

    expect(await screen.findByDisplayValue('R$ 14,00')).toBeInTheDocument()
    expect(screen.getByLabelText('Nome')).toHaveValue('Cookie Red Velvet')
    await saveData()
    expect(savedBodies(api).at(-1)).toMatchObject({ unitPrice: 14, expectedUpdatedAt: VERSION_2 })
  })

  it('keeps what was typed and says so when reloading does not work', async () => {
    fakeApi({ [`PUT ${PRODUCT}`]: OUT_OF_DATE, [`GET ${PRODUCT}`]: { status: 503 } })
    renderForm()

    await typeName('Nome digitado')
    await saveData()
    await userEvent.click(await screen.findByRole('button', { name: 'Recarregar dados' }))

    expect(await screen.findByText('Não foi possível recarregar agora. Tente de novo.')).toBeInTheDocument()
    expect(screen.getByLabelText('Nome')).toHaveValue('Nome digitado')
  })

  it('keeps what was typed and saves with the new version after a status change on the same page', async () => {
    const api = fakeApi({ [`PUT ${PRODUCT}`]: savedWithNewVersion })
    const { newerVersionArrives } = renderForm()

    await typeName('Nome digitado')
    await newerVersionArrives({ status: 'inactive' })
    expect(screen.getByLabelText('Nome')).toHaveValue('Nome digitado')
    await saveData()

    expect(savedBodies(api)[0]).toMatchObject({ name: 'Nome digitado', expectedUpdatedAt: VERSION_2 })
  })

  it('shows the newest data when the product changed elsewhere and nothing was typed', async () => {
    fakeApi({})
    const { newerVersionArrives } = renderForm()

    await newerVersionArrives({ name: 'Nome mudado em outra aba' })

    expect(screen.getByLabelText('Nome')).toHaveValue('Nome mudado em outra aba')
  })

  it('keeps what was typed when the product changed elsewhere, so saving gets the refusal', async () => {
    const api = fakeApi({ [`PUT ${PRODUCT}`]: OUT_OF_DATE })
    const { newerVersionArrives } = renderForm()

    await typeName('Nome digitado')
    await newerVersionArrives({ unitPrice: 20 })
    await saveData()

    expect(screen.getByLabelText('Nome')).toHaveValue('Nome digitado')
    expect(savedBodies(api)[0]).toMatchObject({ expectedUpdatedAt: VERSION_1 })
    expect(await screen.findByRole('button', { name: 'Recarregar dados' })).toBeInTheDocument()
  })
})
