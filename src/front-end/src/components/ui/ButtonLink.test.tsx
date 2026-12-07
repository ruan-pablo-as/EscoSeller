import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { RouterProvider } from 'react-aria-components'
import { describe, expect, it, vi } from 'vitest'
import { ButtonLink } from './ButtonLink'

describe('ButtonLink', () => {
  it('is a link for screen readers, even though it looks like a button', () => {
    render(<ButtonLink href="/login">Entrar</ButtonLink>)

    expect(screen.getByRole('link', { name: 'Entrar' })).toHaveAttribute('href', '/login')
  })

  it('opens pages of the site through the router, without reloading', async () => {
    const navigate = vi.fn()
    render(
      <RouterProvider navigate={navigate}>
        <ButtonLink href="/login">Entrar</ButtonLink>
      </RouterProvider>,
    )

    await userEvent.click(screen.getByRole('link', { name: 'Entrar' }))

    expect(navigate.mock.calls[0][0]).toBe('/login')
  })
})
