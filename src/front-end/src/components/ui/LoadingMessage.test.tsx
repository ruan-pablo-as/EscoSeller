import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { LoadingMessage } from './LoadingMessage'

describe('LoadingMessage', () => {
  it('is announced to screen readers as a status', () => {
    render(<LoadingMessage>Carregando…</LoadingMessage>)

    expect(screen.getByRole('status')).toHaveTextContent('Carregando…')
  })
})
