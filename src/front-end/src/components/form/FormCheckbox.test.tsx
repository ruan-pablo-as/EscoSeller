import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { useForm } from 'react-hook-form'
import { describe, expect, it, vi } from 'vitest'
import { FormCheckbox } from './FormCheckbox'

interface ProductValues {
  isMadeToOrder: boolean
}

function ProductForm({ onSave }: { onSave: (values: ProductValues) => void }) {
  const { control, handleSubmit } = useForm<ProductValues>({ defaultValues: { isMadeToOrder: false } })

  return (
    <form onSubmit={handleSubmit(onSave)}>
      <FormCheckbox control={control} name="isMadeToOrder" label="Sob encomenda" />
      <button type="submit">Salvar</button>
    </form>
  )
}

describe('FormCheckbox', () => {
  it('gives true to the form after a tap', async () => {
    const onSave = vi.fn()
    render(<ProductForm onSave={onSave} />)

    await userEvent.click(screen.getByRole('checkbox', { name: 'Sob encomenda' }))
    await userEvent.click(screen.getByRole('button', { name: 'Salvar' }))

    await waitFor(() => expect(onSave).toHaveBeenCalled())
    expect(onSave.mock.calls[0][0]).toEqual({ isMadeToOrder: true })
  })
})
