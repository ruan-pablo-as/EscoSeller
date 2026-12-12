import { AuthApiError } from '@supabase/auth-js'
import { describe, expect, it, vi } from 'vitest'
import { describeAuthError } from './authErrors'

describe('describeAuthError', () => {
  it('translates a known Supabase error code', () => {
    const error = new AuthApiError('Invalid login credentials', 400, 'invalid_credentials')

    expect(describeAuthError(error)).toBe('E-mail ou senha incorretos.')
  })

  it('shows a generic message for anything else', () => {
    vi.spyOn(console, 'error').mockImplementation(() => {})

    expect(describeAuthError(new Error('boom'))).toBe('Não foi possível concluir agora. Tente de novo em instantes.')
  })
})
