import { describe, expect, it, vi } from 'vitest'
import { ApiError } from '../../lib/apiClient'
import { showFieldErrorsFromApi } from './showFieldErrorsFromApi'

interface ProductValues {
  name: string
  unitPrice: number
}

describe('showFieldErrorsFromApi', () => {
  it('shows each message on its field and moves the focus only to the first one on the screen', () => {
    const setError = vi.fn()
    const error = new ApiError(400, { errors: { unitPrice: ['Informe o preço.'], name: ['Informe o nome do produto.'] } })

    const wasShown = showFieldErrorsFromApi<ProductValues>(error, ['name', 'unitPrice'], setError)

    expect(wasShown).toBe(true)
    expect(setError).toHaveBeenNthCalledWith(1, 'name', { message: 'Informe o nome do produto.' }, { shouldFocus: true })
    expect(setError).toHaveBeenNthCalledWith(2, 'unitPrice', { message: 'Informe o preço.' }, { shouldFocus: false })
  })

  it('leaves to the form an error that is not about these fields', () => {
    const setError = vi.fn()

    const wasShown = showFieldErrorsFromApi<ProductValues>(new TypeError('Failed to fetch'), ['name'], setError)
    const ruleWasShown = showFieldErrorsFromApi<ProductValues>(new ApiError(400, { detail: 'Outra regra.' }), ['name'], setError)

    expect(wasShown).toBe(false)
    expect(ruleWasShown).toBe(false)
    expect(setError).not.toHaveBeenCalled()
  })
})
