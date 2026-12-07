import { zodResolver } from '@hookform/resolvers/zod'
import { isAuthError } from '@supabase/auth-js'
import { useState } from 'react'
import { useForm } from 'react-hook-form'
import { FormTextField } from '../../components/form/FormTextField'
import { Alert, Button } from '../../components/ui'
import { authClient } from '../../lib/authClient'
import { describeAuthError } from './authErrors'
import { type ForgotPasswordValues, forgotPasswordSchema } from './schemas'

// Supabase limits the e-mails sent to an address that has an account. Showing that limit would tell who is a
// customer, so it gets the same answer as a sent link (docs/07).
const EMAIL_LIMIT_REACHED_CODE = 'over_email_send_rate_limit'

/** The answer never says whether the e-mail has an account, so nobody can find out who is a customer. */
export function ForgotPasswordForm() {
  const [formError, setFormError] = useState<string | null>(null)
  const [isSent, setIsSent] = useState(false)
  const { control, handleSubmit, formState } = useForm<ForgotPasswordValues>({
    resolver: zodResolver(forgotPasswordSchema),
    defaultValues: { email: '' },
  })

  async function sendResetLink({ email }: ForgotPasswordValues) {
    setFormError(null)
    const { error } = await authClient.resetPasswordForEmail(email)
    const isEmailLimitReached = isAuthError(error) && error.code === EMAIL_LIMIT_REACHED_CODE
    if (error && !isEmailLimitReached) {
      setFormError(describeAuthError(error))
      return
    }
    setIsSent(true)
  }

  if (isSent) {
    return (
      <Alert tone="success">
        Se existir uma conta com esse e-mail, enviamos um link para criar uma senha nova. Procure também no spam.
      </Alert>
    )
  }

  return (
    <form onSubmit={handleSubmit(sendResetLink)} noValidate className="flex flex-col gap-4">
      {formError && <Alert tone="danger">{formError}</Alert>}
      <FormTextField control={control} name="email" label="E-mail da conta" type="email" autoComplete="email" />
      <Button type="submit" isPending={formState.isSubmitting}>
        Enviar link
      </Button>
    </form>
  )
}
