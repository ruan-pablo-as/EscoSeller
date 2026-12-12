import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { Alert } from './Alert'

describe('Alert', () => {
  it('announces errors right away', () => {
    render(<Alert tone="danger">E-mail ou senha incorretos.</Alert>)

    expect(screen.getByRole('alert')).toHaveTextContent('E-mail ou senha incorretos.')
  })

  it('announces other messages politely', () => {
    render(<Alert tone="success">Dados salvos.</Alert>)

    expect(screen.getByRole('status')).toHaveTextContent('Dados salvos.')
  })
})
