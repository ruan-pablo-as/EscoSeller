import { Card, CardTitle } from '../../components/ui'
import { ProfileForm } from './ProfileForm'
import { useMyProfile } from './useMyProfile'

/** "Meus dados" (CLI-02). CustomerLayout shows the page only after the profile has loaded. */
export function MyProfileCard() {
  const profile = useMyProfile()

  return (
    <Card>
      <CardTitle>Meus dados</CardTitle>
      {profile.data && <ProfileForm profile={profile.data} />}
    </Card>
  )
}
