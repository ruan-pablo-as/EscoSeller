import { zodResolver } from '@hookform/resolvers/zod'
import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { useForm } from 'react-hook-form'
import { I18nProvider } from 'react-aria-components'
import { describe, expect, it, vi } from 'vitest'
import { z } from 'zod'
import { FormNumberField } from './FormNumberField'

const priceSchema = z.object({ unitPrice: z.number({ error: 'Informe o preço.' }) })
type PriceValues = z.infer<typeof priceSchema>

function PriceForm({ onSave }: { onSave: (values: PriceValues) => void }) {
  const { control, handleSubmit } = useForm<PriceValues>({
    resolver: zodResolver(priceSchema),
    defaultValues: { unitPrice: Number.NaN },
  })

  return (
    <I18nProvider locale="pt-BR">
      <form onSubmit={handleSubmit(onSave)} noValidate>
        <FormNumberField control={control} name="unitPrice" label="Preço" formatOptions={{ style: 'currency', currency: 'BRL' }} />
        <button type="submit">Salvar</button>
      </form>
    </I18nProvider>
  )
}

describe('FormNumberField', () => {
  it('treats the empty field as missing and shows the message of the schema', async () => {
    render(<PriceForm onSave={vi.fn()} />)

    await userEvent.click(screen.getByRole('button', { name: 'Salvar' }))

    expect(await screen.findByText('Informe o preço.')).toBeInTheDocument()
    await waitFor(() => expect(screen.getByLabelText('Preço')).toHaveFocus())
  })

  it('gives the typed number to the form', async () => {
    const onSave = vi.fn()
    render(<PriceForm onSave={onSave} />)

    await userEvent.type(screen.getByLabelText('Preço'), '12,5')
    await userEvent.click(screen.getByRole('button', { name: 'Salvar' }))

    await waitFor(() => expect(onSave).toHaveBeenCalled())
    expect(onSave.mock.calls[0][0]).toEqual({ unitPrice: 12.5 })
  })
})
