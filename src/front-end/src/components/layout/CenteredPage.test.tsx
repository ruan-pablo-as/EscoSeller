import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { CenteredPage } from './CenteredPage'

describe('CenteredPage', () => {
  it('shows the title as the page heading, with the content below it', () => {
    render(
      <CenteredPage title="Entrar">
        <p>Formulário de login</p>
      </CenteredPage>,
    )

    expect(screen.getByRole('heading', { level: 1, name: 'Entrar' })).toBeInTheDocument()
    expect(screen.getByText('Formulário de login')).toBeInTheDocument()
  })
})
