import type { Session } from '@supabase/auth-js'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { render } from '@testing-library/react'
import type { ReactNode } from 'react'
import { I18nProvider } from 'react-aria-components'
import { createMemoryRouter, RouterProvider, type RouteObject } from 'react-router'
import { RootLayout } from '../app/RootLayout'
import { AuthContext } from '../features/auth/AuthContext'

export const TEST_USER_ID = '11111111-1111-1111-1111-111111111111'

/** A logged-in session with only what the app reads. */
export function fakeSession(email = 'ana@example.test'): Session {
  return {
    access_token: 'test-access-token',
    user: { id: TEST_USER_ID, email },
  } as Session
}

interface RenderOptions {
  session?: Session | null
  path?: string
  routes?: RouteObject[]
  queryClient?: QueryClient
}

/** Renders a page or component with the router, the query cache, a chosen login and the pt-BR locale, like the real app. */
export function renderWithProviders(element: ReactNode, options: RenderOptions = {}) {
  const { session = null, path = '/', queryClient = createTestQueryClient() } = options
  const routes = options.routes ?? [{ path: '*', element }]
  const router = createMemoryRouter([{ element: <RootLayout />, children: routes }], { initialEntries: [path] })

  render(
    <I18nProvider locale="pt-BR">
      <QueryClientProvider client={queryClient}>
        <AuthContext value={{ session, isLoading: false }}>
          <RouterProvider router={router} />
        </AuthContext>
      </QueryClientProvider>
    </I18nProvider>,
  )

  return { router, queryClient }
}

export function createTestQueryClient() {
  return new QueryClient({ defaultOptions: { queries: { retry: false } } })
}
