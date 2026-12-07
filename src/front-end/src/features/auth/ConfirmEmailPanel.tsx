import { useNavigate } from 'react-router'
import { Alert, Button, Link } from '../../components/ui'
import { authClient } from '../../lib/authClient'
import { withLoginNotice } from './loginNotice'
import { useEmailLinkVerification } from './useEmailLinkVerification'

/** Opened from the sign-up e-mail: {{ .SiteURL }}/auth/confirm?token_hash=...&type=email (docs/08). */
export function ConfirmEmailPanel() {
  const link = useEmailLinkVerification('email')
  const navigate = useNavigate()

  async function confirmEmail() {
    const isConfirmed = await link.verify()
    if (!isConfirmed) {
      return
    }
    // D-71: the link only proves that the e-mail is yours. Asking for the password next keeps out whoever created
    // the account with your e-mail, because that person chose the password.
    await authClient.signOut({ scope: 'local' })
    navigate('/login', { replace: true, state: withLoginNotice('email-confirmed') })
  }

  if (!link.hasToken) {
    return <Alert tone="danger">Este link está incompleto. Abra de novo o link do e-mail.</Alert>
  }

  if (link.status === 'failed') {
    return (
      <div className="flex flex-col gap-3">
        <Alert tone="danger">{link.errorMessage}</Alert>
        <Link href="/login">Ir para o login</Link>
      </div>
    )
  }

  return (
    <div className="flex flex-col gap-4">
      <p className="m-0">Falta só um passo: confirme que este e-mail é seu.</p>
      <Button onPress={confirmEmail} isPending={link.status !== 'waiting-for-click'}>
        Confirmar meu e-mail
      </Button>
    </div>
  )
}
