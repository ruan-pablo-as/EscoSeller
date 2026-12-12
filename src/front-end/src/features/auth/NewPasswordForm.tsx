import { zodResolver } from '@hookform/resolvers/zod'
import { useState } from 'react'
import { useForm } from 'react-hook-form'
import { FormTextField } from '../../components/form/FormTextField'
import { Alert, Button } from '../../components/ui'
import { authClient } from '../../lib/authClient'
import { describeAuthError } from './authErrors'
import { type NewPasswordValues, newPasswordSchema } from './schemas'

export interface NewPasswordFormProps {
  onSaved: () => void
}

/** Sets a new password for the logged-in user (after the recovery link has opened a session). */
export function NewPasswordForm({ onSaved }: NewPasswordFormProps) {
  const [formError, setFormError] = useState<string | null>(null)
  const { control, handleSubmit, formState } = useForm<NewPasswordValues>({
    resolver: zodResolver(newPasswordSchema),
    defaultValues: { password: '', passwordConfirmation: '' },
  })

  async function savePassword({ password }: NewPasswordValues) {
    setFormError(null)
    const { error } = await authClient.updateUser({ password })
    if (error) {
      setFormError(describeAuthError(error))
      return
    }
    onSaved()
  }

  return (
    <form onSubmit={handleSubmit(savePassword)} noValidate className="flex flex-col gap-4">
      {formError && <Alert tone="danger">{formError}</Alert>}
      <FormTextField
        control={control}
        name="password"
        label="Nova senha"
        type="password"
        autoComplete="new-password"
        description="Pelo menos 8 caracteres, com letras e números."
      />
      <FormTextField control={control} name="passwordConfirmation" label="Repita a nova senha" type="password" autoComplete="new-password" />
      <Button type="submit" isPending={formState.isSubmitting}>
        Salvar senha
      </Button>
    </form>
  )
}
