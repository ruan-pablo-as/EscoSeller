import type { Meta, StoryObj } from '@storybook/react-vite'
import { fn } from 'storybook/test'
import { ConfirmDialog } from './ConfirmDialog'

const meta = {
  title: 'UI/ConfirmDialog',
  component: ConfirmDialog,
  args: {
    isOpen: true,
    title: 'Lançar esta produção?',
    children: <p className="m-0">24 Cookie Red Velvet e 12 Brownie de Nutella entram no estoque.</p>,
    confirmLabel: 'Lançar no estoque',
    cancelLabel: 'Voltar e corrigir',
    onConfirm: fn(),
    onCancel: fn(),
  },
  // Each dialog covers the whole frame, so the docs page shows every story in a frame of its own.
  parameters: { docs: { story: { inline: false, height: '360px' } } },
} satisfies Meta<typeof ConfirmDialog>

export default meta
type Story = StoryObj<typeof meta>

export const Primary: Story = {}
export const Danger: Story = {
  args: {
    tone: 'danger',
    title: 'Excluir "Cookie Red Velvet"?',
    children: <p className="m-0">Ele nunca foi vendido, então será apagado de vez. Não dá para desfazer.</p>,
    confirmLabel: 'Excluir',
    cancelLabel: 'Voltar',
  },
}
export const Pending: Story = { args: { isPending: true } }
