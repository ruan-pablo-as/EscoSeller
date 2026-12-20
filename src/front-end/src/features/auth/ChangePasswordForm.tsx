import { zodResolver } from '@hookform/resolvers/zod'
import { isAuthError } from '@supabase/auth-js'
import { useState } from 'react'
import { useForm } from 'react-hook-form'
import { FormTextField } from '../../components/form/FormTextField'
import { Alert, Button } from '../../components/ui'
import { authClient } from '../../lib/authClient'
import { describeAuthError } from './authErrors'
import { type ChangePasswordValues, changePasswordSchema } from './schemas'

// Code that Supabase Auth returns for a wrong current password (errorcode.go). The ErrorCode type of auth-js does
// not list it yet.
const WRONG_CURRENT_PASSWORD_CODE = 'current_password_invalid'

/**
 * CLI-02. The Supabase Auth server checks the current password ("Require current password when changing password",
 * docs/08), so someone holding an open session cannot take over the account without knowing it.
 */
export function ChangePasswordForm() {
  const [formError, setFormError] = useState<string | null>(null)
  const [isSaved, setIsSaved] = useState(false)
  const { control, handleSubmit, formState, reset, setError } = useForm<ChangePasswordValues>({
    resolver: zodResolver(changePasswordSchema),
    defaultValues: { currentPassword: '', password: '', passwordConfirmation: '' },
  })

  async function changePassword({ currentPassword, password }: ChangePasswordValues) {
    setFormError(null)
    setIsSaved(false)
    const { error } = await authClient.updateUser({ password, current_password: currentPassword })
    if (isAuthError(error) && error.code === WRONG_CURRENT_PASSWORD_CODE) {
      setError('currentPassword', { message: 'A senha atual está incorreta.' }, { shouldFocus: true })
      return
    }
    if (error) {
      setFormError(describeAuthError(error))
      return
    }
    reset()
    setIsSaved(true)
  }

  return (
    <form onSubmit={handleSubmit(changePassword)} noValidate className="flex flex-col gap-4">
      {formError && <Alert tone="danger">{formError}</Alert>}
      {isSaved && <Alert tone="success">Senha alterada.</Alert>}
      <FormTextField control={control} name="currentPassword" label="Senha atual" type="password" autoComplete="current-password" />
      <FormTextField
        control={control}
        name="password"
        label="Nova senha"
        type="password"
        autoComplete="new-password"
        description="Pelo menos 8 caracteres, com letras e números."
      />
      <FormTextField control={control} name="passwordConfirmation" label="Repita a nova senha" type="password" autoComplete="new-password" />
      <Button type="submit" variant="secondary" isPending={formState.isSubmitting}>
        Alterar senha
      </Button>
    </form>
  )
}
