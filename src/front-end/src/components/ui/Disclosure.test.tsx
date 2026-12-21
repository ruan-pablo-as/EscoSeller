import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it } from 'vitest'
import { Disclosure } from './Disclosure'

describe('Disclosure', () => {
  it('starts closed and opens with a tap on its title', async () => {
    render(
      <Disclosure title="Descontinuados (2)">
        <p>Brownie de Nutella</p>
      </Disclosure>,
    )
    const trigger = screen.getByRole('button', { name: 'Descontinuados (2)' })
    expect(trigger).toHaveAttribute('aria-expanded', 'false')
    expect(screen.getByText('Brownie de Nutella')).not.toBeVisible()

    await userEvent.click(trigger)

    expect(trigger).toHaveAttribute('aria-expanded', 'true')
    expect(screen.getByText('Brownie de Nutella')).toBeVisible()
  })

  it('makes the title a heading, so the section appears in the outline of the page', () => {
    render(<Disclosure title="Descontinuados (2)">Brownie de Nutella</Disclosure>)

    expect(screen.getByRole('heading', { level: 2, name: 'Descontinuados (2)' })).toBeInTheDocument()
  })
})
