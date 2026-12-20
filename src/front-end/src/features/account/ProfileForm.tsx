import { zodResolver } from '@hookform/resolvers/zod'
import { useState } from 'react'
import { useForm } from 'react-hook-form'
import { z } from 'zod'
import { FormTextField } from '../../components/form/FormTextField'
import { Alert, Button } from '../../components/ui'
import { ApiError } from '../../lib/apiClient'
import { formatPhone } from '../../lib/format'
import { fullNameSchema, phoneSchema } from '../auth'
import type { MyProfile } from './myProfile'
import { useUpdateMyProfile } from './useUpdateMyProfile'

const profileSchema = z.object({ fullName: fullNameSchema, phone: phoneSchema })
type ProfileValues = z.infer<typeof profileSchema>
// Same order as on the screen: the first one with an error gets the focus.
const PROFILE_FIELDS = ['fullName', 'phone'] as const

const COULD_NOT_SAVE = 'Não foi possível salvar agora. Tente de novo em instantes.'

export interface ProfileFormProps {
  profile: MyProfile
}

/** CLI-02: name and phone. The e-mail is the login and cannot be changed here. */
export function ProfileForm({ profile }: ProfileFormProps) {
  const updateProfile = useUpdateMyProfile()
  const [formError, setFormError] = useState<string | null>(null)
  const { control, handleSubmit, setError } = useForm<ProfileValues>({
    resolver: zodResolver(profileSchema),
    defaultValues: { fullName: profile.fullName, phone: profile.phone ? formatPhone(profile.phone) : '' },
  })

  async function saveProfile(values: ProfileValues) {
    setFormError(null)
    try {
      await updateProfile.mutateAsync(values)
    } catch (error) {
      const wasShownOnAField = showFieldErrorsFromApi(error)
      if (!wasShownOnAField) {
        setFormError(describeSaveError(error))
      }
    }
  }

  function showFieldErrorsFromApi(error: unknown): boolean {
    if (!(error instanceof ApiError)) {
      return false
    }

    let wasShownOnAField = false
    for (const field of PROFILE_FIELDS) {
      const message = error.fieldError(field)
      if (message) {
        const isFirstError = !wasShownOnAField
        setError(field, { message }, { shouldFocus: isFirstError })
        wasShownOnAField = true
      }
    }
    return wasShownOnAField
  }

  return (
    <form onSubmit={handleSubmit(saveProfile)} noValidate className="flex flex-col gap-4">
      {updateProfile.isSuccess && <Alert tone="success">Dados salvos.</Alert>}
      {formError && <Alert tone="danger">{formError}</Alert>}
      <FormTextField control={control} name="fullName" label="Nome completo" autoComplete="name" />
      <FormTextField control={control} name="phone" label="Telefone (WhatsApp)" type="tel" autoComplete="tel-national" />
      <p className="m-0 text-sm text-text-muted">E-mail da conta: {profile.email ?? 'não informado'}</p>
      <Button type="submit" isPending={updateProfile.isPending}>
        Salvar dados
      </Button>
    </form>
  )
}

/** A broken business rule comes back as a 400 with its message in pt-BR (docs/05); anything else is temporary. */
function describeSaveError(error: unknown): string {
  const isRuleMessage = error instanceof ApiError && error.status === 400
  return isRuleMessage ? error.message : COULD_NOT_SAVE
}
