import { zodResolver } from '@hookform/resolvers/zod'
import { useState } from 'react'
import { useForm } from 'react-hook-form'
import { FormTextField } from '../../components/form/FormTextField'
import { Alert, Button } from '../../components/ui'
import { authClient } from '../../lib/authClient'
import { brand } from '../../lib/brand'
import { normalizePhone } from '../../lib/phone'
import { describeAuthError } from './authErrors'
import { type SignUpValues, signUpSchema } from './schemas'

/**
 * CLI-01. Name and phone go in the login metadata; the customer is created by the database when the e-mail is
 * confirmed (docs/04). With e-mail confirmation on (docs/08), Supabase answers an e-mail that already has a
 * confirmed account as if it were new and sends nothing, so the form does not reveal who is a customer.
 */
export function SignUpForm() {
  const [formError, setFormError] = useState<string | null>(null)
  const [sentToEmail, setSentToEmail] = useState<string | null>(null)
  const { control, handleSubmit, formState } = useForm<SignUpValues>({
    resolver: zodResolver(signUpSchema),
    defaultValues: { fullName: '', phone: '', email: '', password: '', passwordConfirmation: '' },
  })

  async function signUp(values: SignUpValues) {
    setFormError(null)
    const { error } = await authClient.signUp({
      email: values.email,
      password: values.password,
      options: { data: { full_name: values.fullName, phone: normalizePhone(values.phone) } },
    })

    if (error) {
      setFormError(describeAuthError(error))
      return
    }
    setSentToEmail(values.email)
  }

  if (sentToEmail) {
    return (
      <Alert tone="success">
        Quase lá! Enviamos um link de confirmação para <strong>{sentToEmail}</strong>. Abra o e-mail e toque em
        "Confirmar". Se ele não chegar em alguns minutos, procure no spam.
      </Alert>
    )
  }

  return (
    <form onSubmit={handleSubmit(signUp)} noValidate className="flex flex-col gap-4">
      {formError && <Alert tone="danger">{formError}</Alert>}
      <FormTextField control={control} name="fullName" label="Nome completo" autoComplete="name" />
      <FormTextField
        control={control}
        name="phone"
        label="Telefone (WhatsApp)"
        type="tel"
        autoComplete="tel-national"
        description="Com DDD. A loja usa para falar com você sobre os pedidos."
      />
      <FormTextField control={control} name="email" label="E-mail" type="email" autoComplete="email" />
      <FormTextField
        control={control}
        name="password"
        label="Senha"
        type="password"
        autoComplete="new-password"
        description="Pelo menos 8 caracteres, com letras e números."
      />
      <FormTextField control={control} name="passwordConfirmation" label="Repita a senha" type="password" autoComplete="new-password" />
      <p className="m-0 text-sm text-text-muted">
        Seu nome, telefone e e-mail ficam só com a {brand.name}, para os pedidos e a cobrança.
      </p>
      <Button type="submit" isPending={formState.isSubmitting}>
        Criar conta
      </Button>
    </form>
  )
}
