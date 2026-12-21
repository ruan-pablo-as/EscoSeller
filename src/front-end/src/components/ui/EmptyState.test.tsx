import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { Button } from './Button'
import { EmptyState } from './EmptyState'

describe('EmptyState', () => {
  it('shows the title, the explanation and the next step', () => {
    render(
      <EmptyState title="Nenhum produto ainda" action={<Button>Novo produto</Button>}>
        Cadastre o primeiro.
      </EmptyState>,
    )

    expect(screen.getByText('Nenhum produto ainda')).toBeInTheDocument()
    expect(screen.getByText('Cadastre o primeiro.')).toBeInTheDocument()
    expect(screen.getByRole('button', { name: 'Novo produto' })).toBeInTheDocument()
  })
})
