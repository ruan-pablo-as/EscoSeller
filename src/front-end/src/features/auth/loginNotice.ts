/** What the login page says when an e-mail link sends the person there (D-71). */
const noticeTexts = {
  'email-confirmed': 'E-mail confirmado! Entre com a sua senha.',
  'password-changed': 'Senha alterada. Entre com a senha nova.',
} as const

export type LoginNotice = keyof typeof noticeTexts

/** The navigation state for the login page: navigate('/login', { state: withLoginNotice('email-confirmed') }). */
export function withLoginNotice(notice: LoginNotice) {
  return { notice }
}

export function readLoginNotice(locationState: unknown): string | null {
  const notice = (locationState as { notice?: unknown } | null)?.notice
  const isKnownNotice = typeof notice === 'string' && Object.hasOwn(noticeTexts, notice)
  return isKnownNotice ? noticeTexts[notice as LoginNotice] : null
}
