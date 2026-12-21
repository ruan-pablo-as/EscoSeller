import { screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { renderWithProviders } from '../../test/renderWithProviders'
import { AdminNav } from './AdminNav'

function openAt(path: string) {
  renderWithProviders(<AdminNav />, { path })
}

describe('AdminNav', () => {
  it('marks the section of the page being shown, also on the pages below it', () => {
    openAt('/admin/products/new')

    expect(screen.getByRole('link', { name: 'Produtos' })).toHaveAttribute('aria-current', 'page')
    expect(screen.getByRole('link', { name: 'Painel' })).not.toHaveAttribute('aria-current')
  })

  it('marks "Painel" only on the first page of the panel', () => {
    openAt('/admin')

    expect(screen.getByRole('link', { name: 'Painel' })).toHaveAttribute('aria-current', 'page')
    expect(screen.getByRole('link', { name: 'Produtos' })).not.toHaveAttribute('aria-current')
  })
})
