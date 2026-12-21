import type { ReactNode } from 'react'
import { Dialog, Heading, Modal, ModalOverlay } from 'react-aria-components'
import { Button } from './Button'

export interface ConfirmDialogProps {
  isOpen: boolean
  title: string
  /** What will happen, so the person knows what is being confirmed. */
  children: ReactNode
  confirmLabel: string
  cancelLabel: string
  /** "danger" for what cannot be undone, such as deleting: red button and the alertdialog role. */
  tone?: 'primary' | 'danger'
  /** While the action runs, the dialog stays open and the confirm button shows that it is working. */
  isPending?: boolean
  onConfirm: () => void
  onCancel: () => void
}

const overlay = 'fixed inset-0 z-50 flex items-end justify-center bg-overlay p-4 sm:items-center'
const panel = 'w-full max-w-md rounded-card border-2 border-border bg-surface p-5 text-text shadow-stamp outline-none'

/** Asks before an action that is hard to undo (docs/06), such as deleting a product or launching the production. */
export function ConfirmDialog({
  isOpen,
  title,
  children,
  confirmLabel,
  cancelLabel,
  tone = 'primary',
  isPending = false,
  onConfirm,
  onCancel,
}: ConfirmDialogProps) {
  // Called when the person presses Esc or taps outside the dialog; both are blocked while the action runs.
  function cancelWhenClosed(isOpenNow: boolean) {
    if (!isOpenNow) {
      onCancel()
    }
  }

  return (
    <ModalOverlay
      isOpen={isOpen}
      onOpenChange={cancelWhenClosed}
      isDismissable={!isPending}
      isKeyboardDismissDisabled={isPending}
      className={overlay}
    >
      <Modal className={panel}>
        <Dialog role={tone === 'danger' ? 'alertdialog' : 'dialog'} className="flex flex-col gap-4 outline-none">
          <Heading slot="title" className="m-0 font-display text-xl leading-tight">
            {title}
          </Heading>
          <div className="flex flex-col gap-2">{children}</div>
          <div className="flex flex-wrap justify-end gap-3">
            <Button variant="secondary" onPress={onCancel} isDisabled={isPending}>
              {cancelLabel}
            </Button>
            <Button variant={tone === 'danger' ? 'danger' : 'primary'} onPress={onConfirm} isPending={isPending}>
              {confirmLabel}
            </Button>
          </div>
        </Dialog>
      </Modal>
    </ModalOverlay>
  )
}
