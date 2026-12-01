import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { Card, CardTitle } from './Card'

describe('Card', () => {
  it('renders a named section with its title', () => {
    render(
      <Card aria-label="Saldo">
        <CardTitle>Seu saldo</CardTitle>
      </Card>,
    )

    expect(screen.getByRole('region', { name: 'Saldo' })).toBeInTheDocument()
    expect(screen.getByRole('heading', { name: 'Seu saldo' })).toBeInTheDocument()
  })
})
