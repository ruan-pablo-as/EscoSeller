import { describe, expect, it } from 'vitest'
import { signUpSchema } from './schemas'

const validSignUp = {
  fullName: 'Ana Souza',
  phone: '(41) 99999-8888',
  email: 'ana@example.test',
  password: 'cookies2026',
  passwordConfirmation: 'cookies2026',
}

function firstErrorOf(values: typeof validSignUp) {
  const result = signUpSchema.safeParse(values)
  return result.success ? null : { field: result.error.issues[0].path[0], message: result.error.issues[0].message }
}

describe('signUpSchema', () => {
  it('accepts name, phone with area code, e-mail and a password with letters and numbers', () => {
    expect(signUpSchema.safeParse(validSignUp).success).toBe(true)
  })

  it.each([
    ['fullName', { fullName: '   ' }, 'Informe o seu nome.'],
    ['phone', { phone: '99999-8888' }, 'Informe um telefone com DDD.'],
    ['email', { email: 'ana' }, 'Informe um e-mail válido.'],
    ['password', { password: 'curta1', passwordConfirmation: 'curta1' }, 'Use pelo menos 8 caracteres.'],
    ['password', { password: 'somenteletras', passwordConfirmation: 'somenteletras' }, 'Use letras e números.'],
    ['passwordConfirmation', { passwordConfirmation: 'outra2026' }, 'As senhas não são iguais.'],
  ])('rejects an invalid %s', (field, change, message) => {
    expect(firstErrorOf({ ...validSignUp, ...change })).toEqual({ field, message })
  })
})
