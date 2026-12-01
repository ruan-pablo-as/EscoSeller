import type { Meta, StoryObj } from '@storybook/react-vite'
import { Badge } from './Badge'

const meta = {
  title: 'UI/Badge',
  component: Badge,
  args: { children: 'Sob encomenda', tone: 'warning' },
  argTypes: { tone: { control: 'inline-radio', options: ['neutral', 'accent', 'warning', 'danger', 'success'] } },
} satisfies Meta<typeof Badge>

export default meta
type Story = StoryObj<typeof meta>

export const Warning: Story = {}
export const Danger: Story = { args: { tone: 'danger', children: 'Esgotado' } }
export const Success: Story = { args: { tone: 'success', children: 'Pago' } }

export const AllTones: Story = {
  render: () => (
    <div className="flex flex-wrap gap-4">
      <Badge tone="neutral">Sem previsão de retorno</Badge>
      <Badge tone="accent">Grátis</Badge>
      <Badge tone="warning">Sob encomenda</Badge>
      <Badge tone="danger">Esgotado</Badge>
      <Badge tone="success">Pago</Badge>
    </div>
  ),
}
