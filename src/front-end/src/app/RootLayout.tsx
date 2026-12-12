import { RouterProvider as AriaRouterProvider } from 'react-aria-components'
import { Outlet, useHref, useNavigate } from 'react-router'

/** Makes the React Aria links (components/ui Link) open pages through the router, without reloading the site. */
export function RootLayout() {
  const navigate = useNavigate()

  return (
    <AriaRouterProvider navigate={(path) => navigate(path)} useHref={useHref}>
      <Outlet />
    </AriaRouterProvider>
  )
}
