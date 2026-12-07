import { zodResolver } from '@hookform/resolvers/zod'
import { render, screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { useForm } from 'react-hook-form'
import { describe, expect, it, vi } from 'vitest'
import { z } from 'zod'
import { FormTextField } from './FormTextField'

const nameSchema = z.object({ fullName: z.string().min(1, 'Informe o seu nome.') })
type NameValues = z.infer<typeof nameSchema>

function NameForm({ onSave }: { onSave: (values: NameValues) => void }) {
  const { control, handleSubmit } = useForm<NameValues>({
    resolver: zodResolver(nameSchema),
    defaultValues: { fullName: '' },
  })

  return (
    <form onSubmit={handleSubmit(onSave)} noValidate>
      <FormTextField control={control} name="fullName" label="Nome completo" />
      <button type="submit">Salvar</button>
    </form>
  )
}

describe('FormTextField', () => {
  it('shows the Zod message and marks the field as invalid', async () => {
    render(<NameForm onSave={vi.fn()} />)

    await userEvent.click(screen.getByRole('button', { name: 'Salvar' }))

    expect(await screen.findByText('Informe o seu nome.')).toBeInTheDocument()
    expect(screen.getByLabelText('Nome completo')).toHaveAttribute('aria-invalid', 'true')
  })

  it('gives the typed value to the form', async () => {
    const onSave = vi.fn()
    render(<NameForm onSave={onSave} />)

    await userEvent.type(screen.getByLabelText('Nome completo'), 'Ana Souza')
    await userEvent.click(screen.getByRole('button', { name: 'Salvar' }))

    await waitFor(() => expect(onSave).toHaveBeenCalled())
    expect(onSave.mock.calls[0][0]).toEqual({ fullName: 'Ana Souza' })
  })
})
