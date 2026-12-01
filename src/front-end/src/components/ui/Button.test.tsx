import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import { Button } from './Button'

describe('Button', () => {
  it('calls onPress when clicked', async () => {
    const onPress = vi.fn()
    render(<Button onPress={onPress}>Adicionar</Button>)

    await userEvent.click(screen.getByRole('button', { name: 'Adicionar' }))

    expect(onPress).toHaveBeenCalledOnce()
  })

  it('does not call onPress when disabled', async () => {
    const onPress = vi.fn()
    render(
      <Button onPress={onPress} isDisabled>
        Esgotado
      </Button>,
    )

    await userEvent.click(screen.getByRole('button', { name: 'Esgotado' }))

    expect(onPress).not.toHaveBeenCalled()
  })
})
