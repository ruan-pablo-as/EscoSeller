import { Outlet } from 'react-router'
import { AdminNav } from './AdminNav'
import { AppHeader } from './AppHeader'
import { OwnerSwitch } from './OwnerSwitch'

/** The owner panel (docs/06): header, the page and the sections. */
export function AdminLayout() {
  return (
    <div className="flex min-h-dvh flex-col">
      <AppHeader subtitle="Painel do dono">
        <OwnerSwitch currentArea="owner" />
      </AppHeader>
      <div className="flex flex-1 flex-col md:flex-row">
        <main className="mx-auto w-full max-w-5xl flex-1 px-5 py-6">
          <Outlet />
        </main>
        <AdminNav />
      </div>
    </div>
  )
}
