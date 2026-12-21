import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import type { ReactNode } from 'react'
import { I18nProvider } from 'react-aria-components'
import { describe, expect, it, vi } from 'vitest'
import { NumberField } from './NumberField'

function renderInPtBr(element: ReactNode) {
  return render(<I18nProvider locale="pt-BR">{element}</I18nProvider>)
}

describe('NumberField', () => {
  it('reads a price written with a decimal comma and shows it in reais', async () => {
    const onChange = vi.fn()
    renderInPtBr(<NumberField label="Preço" formatOptions={{ style: 'currency', currency: 'BRL' }} onChange={onChange} />)

    await userEvent.type(screen.getByLabelText('Preço'), '1234,5')
    await userEvent.tab()

    expect(onChange).toHaveBeenLastCalledWith(1234.5)
    expect(screen.getByLabelText('Preço')).toHaveValue('R$\u00a01.234,50')
  })

  it('gives NaN when the field is emptied', async () => {
    const onChange = vi.fn()
    renderInPtBr(<NumberField label="Quantidade" defaultValue={12} onChange={onChange} />)

    await userEvent.clear(screen.getByLabelText('Quantidade'))
    await userEvent.tab()

    expect(onChange).toHaveBeenLastCalledWith(Number.NaN)
  })

  it('shows the error message and marks the field as invalid', () => {
    renderInPtBr(<NumberField label="Preço" isInvalid errorMessage="Informe o preço." />)

    expect(screen.getByText('Informe o preço.')).toBeInTheDocument()
    expect(screen.getByLabelText('Preço')).toHaveAttribute('aria-invalid', 'true')
  })
})
