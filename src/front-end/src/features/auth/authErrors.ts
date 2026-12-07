import { isAuthError } from '@supabase/auth-js'

/** Supabase Auth error codes shown in pt-BR. Anything else gets a generic message (the details stay in the console). */
const messageByCode: Record<string, string> = {
  invalid_credentials: 'E-mail ou senha incorretos.',
  email_not_confirmed: 'Confirme o seu e-mail antes de entrar. Procure a mensagem também no spam.',
  user_already_exists: 'Já existe uma conta com esse e-mail. Tente entrar ou recuperar a senha.',
  email_exists: 'Já existe uma conta com esse e-mail. Tente entrar ou recuperar a senha.',
  weak_password: 'Senha fraca: use pelo menos 8 caracteres, com letras e números.',
  same_password: 'A nova senha precisa ser diferente da atual.',
  over_email_send_rate_limit: 'Muitos e-mails enviados. Espere alguns minutos e tente de novo.',
  over_request_rate_limit: 'Muitas tentativas. Espere alguns minutos e tente de novo.',
  otp_expired: 'Este link expirou ou já foi usado. Peça um novo.',
  signup_disabled: 'O cadastro está fechado no momento.',
}

const GENERIC_MESSAGE = 'Não foi possível concluir agora. Tente de novo em instantes.'

export function describeAuthError(error: unknown): string {
  if (isAuthError(error) && error.code && error.code in messageByCode) {
    return messageByCode[error.code]
  }

  console.error(error)
  return GENERIC_MESSAGE
}
