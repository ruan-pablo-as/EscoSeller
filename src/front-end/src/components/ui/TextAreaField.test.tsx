import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import { TextAreaField } from './TextAreaField'

describe('TextAreaField', () => {
  it('accepts line breaks', async () => {
    const onChange = vi.fn()
    render(<TextAreaField label="Descrição" onChange={onChange} />)

    await userEvent.type(screen.getByLabelText('Descrição'), 'Massa crocante{Enter}Gotas de chocolate')

    expect(onChange).toHaveBeenLastCalledWith('Massa crocante\nGotas de chocolate')
  })

  it('shows the description and the error message, and marks the field as invalid', () => {
    render(
      <TextAreaField
        label="Descrição"
        description="Aparece para os clientes."
        isInvalid
        errorMessage="Use no máximo 1000 caracteres."
      />,
    )

    expect(screen.getByText('Aparece para os clientes.')).toBeInTheDocument()
    expect(screen.getByText('Use no máximo 1000 caracteres.')).toBeInTheDocument()
    expect(screen.getByLabelText('Descrição')).toHaveAttribute('aria-invalid', 'true')
  })
})
