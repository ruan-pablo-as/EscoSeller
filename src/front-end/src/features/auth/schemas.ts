import { z } from 'zod'
import { normalizePhone } from '../../lib/phone'

/** Same limit as the API and the sign-up trigger (docs/04). */
export const FULL_NAME_MAX_LENGTH = 120

/** Supabase Auth must be set to the same rule: at least 8 characters, letters and digits (docs/08). */
export const PASSWORD_MIN_LENGTH = 8

const CONTROL_CHARACTERS = /\p{Cc}/u

export const fullNameSchema = z
  .string()
  .trim()
  .min(1, 'Informe o seu nome.')
  .max(FULL_NAME_MAX_LENGTH, `Use no máximo ${FULL_NAME_MAX_LENGTH} caracteres.`)
  .refine((fullName) => !CONTROL_CHARACTERS.test(fullName), 'O nome tem caracteres inválidos.')

export const phoneSchema = z.string().refine((phone) => normalizePhone(phone) !== null, 'Informe um telefone com DDD.')

export const emailSchema = z.email('Informe um e-mail válido.')

export const passwordSchema = z
  .string()
  .min(PASSWORD_MIN_LENGTH, `Use pelo menos ${PASSWORD_MIN_LENGTH} caracteres.`)
  .refine((password) => /\p{L}/u.test(password) && /\d/.test(password), 'Use letras e números.')

const newPasswordFields = {
  password: passwordSchema,
  passwordConfirmation: z.string(),
}

function passwordsMatch(fields: { password: string; passwordConfirmation: string }) {
  return fields.password === fields.passwordConfirmation
}

const passwordsMismatch = { path: ['passwordConfirmation'], error: 'As senhas não são iguais.' }

export const signUpSchema = z
  .object({ fullName: fullNameSchema, phone: phoneSchema, email: emailSchema, ...newPasswordFields })
  .refine(passwordsMatch, passwordsMismatch)

export const loginSchema = z.object({
  email: emailSchema,
  password: z.string().min(1, 'Informe a sua senha.'),
})

export const forgotPasswordSchema = z.object({ email: emailSchema })

export const newPasswordSchema = z.object(newPasswordFields).refine(passwordsMatch, passwordsMismatch)

export const changePasswordSchema = z
  .object({ currentPassword: z.string().min(1, 'Informe a senha atual.'), ...newPasswordFields })
  .refine(passwordsMatch, passwordsMismatch)

export type SignUpValues = z.infer<typeof signUpSchema>
export type LoginValues = z.infer<typeof loginSchema>
export type ForgotPasswordValues = z.infer<typeof forgotPasswordSchema>
export type NewPasswordValues = z.infer<typeof newPasswordSchema>
export type ChangePasswordValues = z.infer<typeof changePasswordSchema>
