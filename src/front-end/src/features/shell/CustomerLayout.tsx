import type { UseQueryResult } from '@tanstack/react-query'
import { Outlet } from 'react-router'
import { Button, ButtonLink, LoadingMessage } from '../../components/ui'
import { type MyProfile, useMyProfile } from '../account'
import { CUSTOMER_HOME } from '../auth'
import { AccountProblem } from './AccountProblem'
import { AppHeader } from './AppHeader'
import { OwnerSwitch } from './OwnerSwitch'
import { useSignOut } from './useSignOut'

/**
 * The customer area (docs/06): header, the page and the bottom navigation, mobile-first. The header shows whose
 * account is open, so nobody keeps using someone else's login by mistake.
 */
export function CustomerLayout() {
  const profile = useMyProfile()
  const signOut = useSignOut()

  return (
    <div className="flex min-h-dvh flex-col">
      <AppHeader subtitle={profile.data?.fullName}>
        <OwnerSwitch currentArea="customer" />
      </AppHeader>
      <main className="mx-auto w-full max-w-2xl flex-1 px-5 py-6">
        <PageOrAccountProblem profile={profile} />
      </main>
      <nav aria-label="Navegação principal" className="sticky bottom-0 border-t-2 border-border bg-surface">
        <ul className="m-0 flex list-none items-center justify-around gap-2 p-2">
          <li>
            <ButtonLink href={CUSTOMER_HOME} variant="ghost" size="sm">
              Comprar
            </ButtonLink>
          </li>
          <li>
            <ButtonLink href="/account" variant="ghost" size="sm">
              Minha conta
            </ButtonLink>
          </li>
          <li>
            <Button variant="ghost" size="sm" onPress={signOut}>
              Sair
            </Button>
          </li>
        </ul>
      </nav>
    </div>
  )
}

/** Once the profile has loaded, a failed refresh in the background keeps the page open with the data it has. */
function PageOrAccountProblem({ profile }: { profile: UseQueryResult<MyProfile> }) {
  if (profile.data) {
    return <Outlet />
  }

  if (profile.isError) {
    return <AccountProblem error={profile.error} onRetry={() => profile.refetch()} />
  }

  return <LoadingMessage>Carregando…</LoadingMessage>
}
