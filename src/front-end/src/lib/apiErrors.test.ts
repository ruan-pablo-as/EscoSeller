import { describe, expect, it } from 'vitest'
import { ApiError } from './apiClient'
import { describeSaveError, isConnectionFailure, isOutOfDate } from './apiErrors'

const brokenRule = new ApiError(400, { detail: 'O estoque já é 24.' })
const outOfDate = new ApiError(409, { detail: 'Os dados mudaram.' })
const serverDown = new ApiError(503, {})
const droppedConnection = new TypeError('Failed to fetch')

describe('apiErrors', () => {
  it('shows the message of a broken rule as the API wrote it', () => {
    expect(describeSaveError(brokenRule)).toBe('O estoque já é 24.')
  })

  it('asks to try again after any other failure, with the message of the screen when it has one', () => {
    expect(describeSaveError(serverDown)).toBe('Não foi possível salvar agora. Tente de novo em instantes.')
    expect(describeSaveError(droppedConnection, 'Não foi possível excluir agora.')).toBe('Não foi possível excluir agora.')
  })

  it('tells a page out of date (D-82) from a dropped connection', () => {
    expect(isOutOfDate(outOfDate)).toBe(true)
    expect(isOutOfDate(brokenRule)).toBe(false)
    expect(isConnectionFailure(droppedConnection)).toBe(true)
    expect(isConnectionFailure(serverDown)).toBe(false)
  })
})
