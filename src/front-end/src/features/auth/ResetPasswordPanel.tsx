import { useNavigate } from 'react-router'
import { Alert, Button, Link } from '../../components/ui'
import { authClient } from '../../lib/authClient'
import { withLoginNotice } from './loginNotice'
import { NewPasswordForm } from './NewPasswordForm'
import { useEmailLinkVerification } from './useEmailLinkVerification'

/** Opened from the recovery e-mail: {{ .SiteURL }}/auth/reset-password?token_hash=...&type=recovery (docs/08). */
export function ResetPasswordPanel() {
  const link = useEmailLinkVerification('recovery')
  const navigate = useNavigate()

  async function logInWithTheNewPassword() {
    // D-71: ends every session of the account, including one opened by whoever knew the old password. Without
    // internet that fails, and the 'local' sign-out at least closes this browser.
    const { error } = await authClient.signOut()
    if (error) {
      await authClient.signOut({ scope: 'local' })
    }
    navigate('/login', { replace: true, state: withLoginNotice('password-changed') })
  }

  if (!link.hasToken) {
    return <Alert tone="danger">Este link está incompleto. Abra de novo o link do e-mail.</Alert>
  }

  if (link.status === 'failed') {
    return (
      <div className="flex flex-col gap-3">
        <Alert tone="danger">{link.errorMessage}</Alert>
        <Link href="/forgot-password">Pedir outro link</Link>
      </div>
    )
  }

  if (link.status === 'verified') {
    return (
      <div className="flex flex-col gap-4">
        {/* The e-mail shows which account the link opened, in case someone sent a link of another account. */}
        {link.email && (
          <p className="m-0">
            Senha nova para <strong>{link.email}</strong>.
          </p>
        )}
        <NewPasswordForm onSaved={logInWithTheNewPassword} />
      </div>
    )
  }

  return (
    <Button onPress={link.verify} isPending={link.status === 'verifying'}>
      Continuar
    </Button>
  )
}
