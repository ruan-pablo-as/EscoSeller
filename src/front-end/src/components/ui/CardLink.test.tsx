import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { CardLink } from './CardLink'

describe('CardLink', () => {
  it('makes the whole card a link, named by its content', () => {
    render(
      <CardLink href="/admin/products/abc">
        <span>Cookie Red Velvet</span> <span>R$ 12,50</span>
      </CardLink>,
    )

    expect(screen.getByRole('link', { name: 'Cookie Red Velvet R$ 12,50' })).toHaveAttribute('href', '/admin/products/abc')
  })
})
