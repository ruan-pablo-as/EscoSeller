import { ButtonLink } from '../../components/ui'
import { useMyProfile } from '../account'
import { CUSTOMER_HOME } from '../auth'

export interface OwnerSwitchProps {
  /** The area being shown now; the link goes to the other one. */
  currentArea: 'customer' | 'owner'
}

/** D-64: the owner is also a customer and moves between the two areas without logging out. Hidden for everyone else. */
export function OwnerSwitch({ currentArea }: OwnerSwitchProps) {
  const profile = useMyProfile()

  if (!profile.data?.isOwner) {
    return null
  }

  return currentArea === 'customer' ? (
    <ButtonLink href="/admin" variant="ghost" size="sm">
      Painel do dono
    </ButtonLink>
  ) : (
    <ButtonLink href={CUSTOMER_HOME} variant="ghost" size="sm">
      Área do cliente
    </ButtonLink>
  )
}
