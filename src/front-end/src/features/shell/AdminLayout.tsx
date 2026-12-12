import { Outlet } from 'react-router'
import { AppHeader } from './AppHeader'
import { OwnerSwitch } from './OwnerSwitch'

/** The owner panel (docs/06). The sections (orders, products, customers...) arrive in the next phases. */
export function AdminLayout() {
  return (
    <div className="flex min-h-dvh flex-col">
      <AppHeader subtitle="Painel do dono">
        <OwnerSwitch currentArea="owner" />
      </AppHeader>
      <main className="mx-auto w-full max-w-5xl flex-1 px-5 py-6">
        <Outlet />
      </main>
    </div>
  )
}
