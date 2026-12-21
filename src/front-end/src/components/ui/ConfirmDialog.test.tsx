import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { describe, expect, it, vi } from 'vitest'
import { ConfirmDialog, type ConfirmDialogProps } from './ConfirmDialog'

function renderDialog(props: Partial<ConfirmDialogProps> = {}) {
  const onConfirm = vi.fn()
  const onCancel = vi.fn()
  render(
    <ConfirmDialog
      isOpen
      title="Excluir o produto?"
      confirmLabel="Excluir"
      cancelLabel="Voltar"
      onConfirm={onConfirm}
      onCancel={onCancel}
      {...props}
    >
      <p>Não dá para desfazer.</p>
    </ConfirmDialog>,
  )
  return { onConfirm, onCancel }
}

describe('ConfirmDialog', () => {
  it('shows the question, named by its title', () => {
    renderDialog()

    expect(screen.getByRole('dialog', { name: 'Excluir o produto?' })).toHaveTextContent('Não dá para desfazer.')
  })

  it('uses the alertdialog role for what cannot be undone', () => {
    renderDialog({ tone: 'danger' })

    expect(screen.getByRole('alertdialog', { name: 'Excluir o produto?' })).toBeInTheDocument()
  })

  it('confirms and cancels with its buttons', async () => {
    const { onConfirm, onCancel } = renderDialog()

    await userEvent.click(screen.getByRole('button', { name: 'Excluir' }))
    await userEvent.click(screen.getByRole('button', { name: 'Voltar' }))

    expect(onConfirm).toHaveBeenCalledOnce()
    expect(onCancel).toHaveBeenCalledOnce()
  })

  it('cancels with Esc', async () => {
    const { onCancel } = renderDialog()

    await userEvent.keyboard('{Escape}')

    expect(onCancel).toHaveBeenCalledOnce()
  })

  it('cannot be closed while the action runs', async () => {
    const { onCancel } = renderDialog({ isPending: true })

    await userEvent.keyboard('{Escape}')

    expect(onCancel).not.toHaveBeenCalled()
    expect(screen.getByRole('button', { name: 'Voltar' })).toBeDisabled()
  })

  it('shows nothing while closed', () => {
    renderDialog({ isOpen: false })

    expect(screen.queryByRole('dialog')).not.toBeInTheDocument()
  })
})
