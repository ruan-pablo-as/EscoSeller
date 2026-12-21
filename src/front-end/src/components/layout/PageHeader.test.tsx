import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { Button } from '../ui'
import { PageHeader } from './PageHeader'

describe('PageHeader', () => {
  it('shows the title as the heading of the page, with the way back and the actions', () => {
    render(
      <PageHeader title="Novo produto" back={{ href: '/admin/products', label: 'Produtos' }} actions={<Button>Salvar</Button>}>
        Ele nasce como rascunho.
      </PageHeader>,
    )

    expect(screen.getByRole('heading', { level: 1, name: 'Novo produto' })).toBeInTheDocument()
    expect(screen.getByRole('link', { name: 'Produtos' })).toHaveAttribute('href', '/admin/products')
    expect(screen.getByRole('button', { name: 'Salvar' })).toBeInTheDocument()
    expect(screen.getByText('Ele nasce como rascunho.')).toBeInTheDocument()
  })
})
