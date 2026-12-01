import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { ApiStatus } from './ApiStatus'

describe('ApiStatus', () => {
  it.each([
    ['online', 'API online'],
    ['waking-up', 'Acordando o servidor…'],
    ['offline', 'API indisponível'],
    ['not-configured', 'API não configurada'],
  ] as const)('shows a readable label for %s', (status, label) => {
    render(<ApiStatus status={status} />)

    expect(screen.getByRole('status')).toHaveTextContent(label)
  })
})
