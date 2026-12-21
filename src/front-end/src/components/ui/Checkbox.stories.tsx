import type { Meta, StoryObj } from '@storybook/react-vite'
import { Checkbox } from './Checkbox'

const meta = {
  title: 'UI/Checkbox',
  component: Checkbox,
  args: { label: 'Sob encomenda' },
} satisfies Meta<typeof Checkbox>

export default meta
type Story = StoryObj<typeof meta>

export const Default: Story = {}
export const Selected: Story = { args: { defaultSelected: true } }
export const WithDescription: Story = {
  args: { description: 'Vende sem estoque: você combina com o cliente e produz depois do pedido.' },
}
export const Disabled: Story = { args: { isDisabled: true } }
