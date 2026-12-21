import { ApiError } from './apiClient'

const COULD_NOT_SAVE = 'Não foi possível salvar agora. Tente de novo em instantes.'

/** 409: the data changed after the page loaded it (D-82). */
export function isOutOfDate(error: unknown): error is ApiError {
  return error instanceof ApiError && error.status === 409
}

/** The connection dropped before the answer: the request may or may not have reached the API. */
export function isConnectionFailure(error: unknown): boolean {
  return !(error instanceof ApiError)
}

/**
 * A broken business rule comes back as a 400 with its message in pt-BR (docs/05). Any other failure is temporary, so
 * it gets the fallback, which asks to try again.
 */
export function describeSaveError(error: unknown, fallback = COULD_NOT_SAVE): string {
  const isRuleMessage = error instanceof ApiError && error.status === 400
  return isRuleMessage ? error.message : fallback
}
