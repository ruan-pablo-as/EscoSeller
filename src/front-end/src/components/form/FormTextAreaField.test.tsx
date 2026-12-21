import { zodResolver } from '@hookform/resolvers/zod'
import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { useForm } from 'react-hook-form'
import { describe, expect, it, vi } from 'vitest'
import { z } from 'zod'
import { FormTextAreaField } from './FormTextAreaField'

const descriptionSchema = z.object({ description: z.string().max(10, 'Use no máximo 10 caracteres.') })
type DescriptionValues = z.infer<typeof descriptionSchema>

function DescriptionForm({ onSave }: { onSave: (values: DescriptionValues) => void }) {
  const { control, handleSubmit } = useForm<DescriptionValues>({
    resolver: zodResolver(descriptionSchema),
    defaultValues: { description: '' },
  })

  return (
    <form onSubmit={handleSubmit(onSave)} noValidate>
      <FormTextAreaField control={control} name="description" label="Descrição" />
      <button type="submit">Salvar</button>
    </form>
  )
}

describe('FormTextAreaField', () => {
  it('shows the Zod message and moves the focus to the field', async () => {
    render(<DescriptionForm onSave={vi.fn()} />)

    await userEvent.type(screen.getByLabelText('Descrição'), 'Texto comprido demais')
    await userEvent.click(screen.getByRole('button', { name: 'Salvar' }))

    expect(await screen.findByText('Use no máximo 10 caracteres.')).toBeInTheDocument()
    await waitFor(() => expect(screen.getByLabelText('Descrição')).toHaveFocus())
  })

  it('gives the typed text, with its line breaks, to the form', async () => {
    const onSave = vi.fn()
    render(<DescriptionForm onSave={onSave} />)

    await userEvent.type(screen.getByLabelText('Descrição'), 'Doce{Enter}Leve')
    await userEvent.click(screen.getByRole('button', { name: 'Salvar' }))

    await waitFor(() => expect(onSave).toHaveBeenCalled())
    expect(onSave.mock.calls[0][0]).toEqual({ description: 'Doce\nLeve' })
  })
})
