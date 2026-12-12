import { zodResolver } from '@hookform/resolvers/zod'
import { useState } from 'react'
import { useForm } from 'react-hook-form'
import { useLocation } from 'react-router'
import { FormTextField } from '../../components/form/FormTextField'
import { Alert, Button } from '../../components/ui'
import { authClient } from '../../lib/authClient'
import { describeAuthError } from './authErrors'
import { readLoginNotice } from './loginNotice'
import { type LoginValues, loginSchema } from './schemas'

/** After a successful login the session changes and RedirectIfLoggedIn takes the person into the site. */
export function LoginForm() {
  const notice = readLoginNotice(useLocation().state)
  const [formError, setFormError] = useState<string | null>(null)
  const { control, handleSubmit, formState } = useForm<LoginValues>({
    resolver: zodResolver(loginSchema),
    defaultValues: { email: '', password: '' },
  })

  async function logIn(values: LoginValues) {
    setFormError(null)
    const { error } = await authClient.signInWithPassword(values)
    if (error) {
      setFormError(describeAuthError(error))
    }
  }

  return (
    <form onSubmit={handleSubmit(logIn)} noValidate className="flex flex-col gap-4">
      {notice && <Alert tone="success">{notice}</Alert>}
      {formError && <Alert tone="danger">{formError}</Alert>}
      <FormTextField control={control} name="email" label="E-mail" type="email" autoComplete="email" />
      <FormTextField control={control} name="password" label="Senha" type="password" autoComplete="current-password" />
      <Button type="submit" isPending={formState.isSubmitting}>
        Entrar
      </Button>
    </form>
  )
}
