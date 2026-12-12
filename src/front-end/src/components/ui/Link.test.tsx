import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { RouterProvider } from 'react-aria-components'
import { describe, expect, it, vi } from 'vitest'
import { Link } from './Link'

describe('Link', () => {
  it('points to the given address', () => {
    render(<Link href="/forgot-password">Esqueci a senha</Link>)

    expect(screen.getByRole('link', { name: 'Esqueci a senha' })).toHaveAttribute('href', '/forgot-password')
  })

  it('opens pages of the site through the router, without reloading', async () => {
    const navigate = vi.fn()
    render(
      <RouterProvider navigate={navigate}>
        <Link href="/forgot-password">Esqueci a senha</Link>
      </RouterProvider>,
    )

    await userEvent.click(screen.getByRole('link', { name: 'Esqueci a senha' }))

    expect(navigate.mock.calls[0][0]).toBe('/forgot-password')
  })
})
