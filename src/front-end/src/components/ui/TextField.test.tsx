import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import { TextField } from './TextField'

describe('TextField', () => {
  it('links the label to the input and reports typed text', async () => {
    const onChange = vi.fn()
    render(<TextField label="Nome completo" onChange={onChange} />)

    await userEvent.type(screen.getByLabelText('Nome completo'), 'Ana')

    expect(onChange).toHaveBeenLastCalledWith('Ana')
  })

  it('shows the error message when invalid', () => {
    render(<TextField label="E-mail" isInvalid errorMessage="Informe um e-mail válido." />)

    expect(screen.getByText('Informe um e-mail válido.')).toBeInTheDocument()
  })
})
