import type { Meta, StoryObj } from '@storybook/react-vite'
import { TextField } from './TextField'

const meta = {
  title: 'UI/TextField',
  component: TextField,
  args: { label: 'Nome completo', placeholder: 'Como você quer ser chamado' },
  decorators: [(Story) => <div className="max-w-sm"><Story /></div>],
} satisfies Meta<typeof TextField>

export default meta
type Story = StoryObj<typeof meta>

export const Default: Story = {}
export const WithDescription: Story = {
  args: { label: 'Telefone', placeholder: '(41) 90000-0000', description: 'Usado só para contato sobre pedidos.' },
}
export const Invalid: Story = {
  args: { label: 'E-mail', defaultValue: 'nao-e-email', isInvalid: true, errorMessage: 'Informe um e-mail válido.' },
}
export const Disabled: Story = { args: { isDisabled: true, defaultValue: 'Campo bloqueado' } }
