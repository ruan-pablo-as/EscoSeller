import { screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { fakeSession, renderWithProviders } from '../../test/renderWithProviders'
import { RequireAuth } from './RequireAuth'

const routes = [
  { path: '/login', element: <p>Página de login</p> },
  { element: <RequireAuth />, children: [{ path: '/account', element: <p>Minha conta</p> }] },
]

describe('RequireAuth', () => {
  it('sends whoever is not logged in to the login, remembering the page', () => {
    const { router } = renderWithProviders(null, { routes, path: '/account' })

    expect(screen.getByText('Página de login')).toBeInTheDocument()
    expect(router.state.location.state).toEqual({ from: '/account' })
  })

  it('shows the page to whoever is logged in', () => {
    renderWithProviders(null, { routes, path: '/account', session: fakeSession() })

    expect(screen.getByText('Minha conta')).toBeInTheDocument()
  })
})
