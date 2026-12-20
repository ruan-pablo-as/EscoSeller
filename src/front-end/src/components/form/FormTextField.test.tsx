import { zodResolver } from '@hookform/resolvers/zod'
import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { useForm } from 'react-hook-form'
import { describe, expect, it, vi } from 'vitest'
import { z } from 'zod'
import { FormTextField } from './FormTextField'

const contactSchema = z.object({
  fullName: z.string().min(1, 'Informe o seu nome.'),
  city: z.string().min(1, 'Informe a sua cidade.'),
})
type ContactValues = z.infer<typeof contactSchema>

function ContactForm({ onSave }: { onSave: (values: ContactValues) => void }) {
  const { control, handleSubmit } = useForm<ContactValues>({
    resolver: zodResolver(contactSchema),
    defaultValues: { fullName: '', city: '' },
  })

  return (
    <form onSubmit={handleSubmit(onSave)} noValidate>
      <FormTextField control={control} name="fullName" label="Nome completo" />
      <FormTextField control={control} name="city" label="Cidade" />
      <button type="submit">Salvar</button>
    </form>
  )
}

describe('FormTextField', () => {
  it('shows the Zod message and marks the field as invalid', async () => {
    render(<ContactForm onSave={vi.fn()} />)

    await userEvent.click(screen.getByRole('button', { name: 'Salvar' }))

    expect(await screen.findByText('Informe o seu nome.')).toBeInTheDocument()
    expect(screen.getByLabelText('Nome completo')).toHaveAttribute('aria-invalid', 'true')
  })

  it('moves the focus to the first invalid field', async () => {
    render(<ContactForm onSave={vi.fn()} />)

    await userEvent.click(screen.getByRole('button', { name: 'Salvar' }))

    await waitFor(() => expect(screen.getByLabelText('Nome completo')).toHaveFocus())
  })

  it('skips the valid fields when moving the focus', async () => {
    render(<ContactForm onSave={vi.fn()} />)

    await userEvent.type(screen.getByLabelText('Nome completo'), 'Ana Souza')
    await userEvent.click(screen.getByRole('button', { name: 'Salvar' }))

    await waitFor(() => expect(screen.getByLabelText('Cidade')).toHaveFocus())
  })

  it('gives the typed value to the form', async () => {
    const onSave = vi.fn()
    render(<ContactForm onSave={onSave} />)

    await userEvent.type(screen.getByLabelText('Nome completo'), 'Ana Souza')
    await userEvent.type(screen.getByLabelText('Cidade'), 'Curitiba')
    await userEvent.click(screen.getByRole('button', { name: 'Salvar' }))

    await waitFor(() => expect(onSave).toHaveBeenCalled())
    expect(onSave.mock.calls[0][0]).toEqual({ fullName: 'Ana Souza', city: 'Curitiba' })
  })
})
