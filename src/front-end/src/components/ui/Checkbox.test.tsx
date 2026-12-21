import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import { Checkbox } from './Checkbox'

describe('Checkbox', () => {
  it('is checked with a tap and tells the new state', async () => {
    const onChange = vi.fn()
    render(<Checkbox label="Sob encomenda" onChange={onChange} />)

    await userEvent.click(screen.getByRole('checkbox', { name: 'Sob encomenda' }))

    expect(onChange).toHaveBeenCalledWith(true)
    expect(screen.getByRole('checkbox', { name: 'Sob encomenda' })).toBeChecked()
  })

  it('gives the description to screen readers together with the checkbox', () => {
    render(<Checkbox label="Sob encomenda" description="Vende sem estoque." />)

    expect(screen.getByRole('checkbox', { name: 'Sob encomenda' })).toHaveAccessibleDescription('Vende sem estoque.')
  })
})
