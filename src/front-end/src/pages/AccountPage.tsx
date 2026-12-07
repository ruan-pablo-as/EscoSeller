import { Card, CardTitle } from '../components/ui'
import { MyProfileCard } from '../features/account'
import { ChangePasswordForm } from '../features/auth'

/** "Minha conta" (CLI-02). */
export function AccountPage() {
  return (
    <div className="flex flex-col gap-6">
      <MyProfileCard />
      <Card>
        <CardTitle>Senha</CardTitle>
        <ChangePasswordForm />
      </Card>
    </div>
  )
}
