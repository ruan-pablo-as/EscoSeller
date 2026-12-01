import type { Meta, StoryObj } from '@storybook/react-vite'
import { Button } from './Button'
import { Card, CardTitle } from './Card'

const meta = {
  title: 'UI/Card',
  component: Card,
  args: { children: null },
} satisfies Meta<typeof Card>

export default meta
type Story = StoryObj<typeof meta>

export const Default: Story = {
  render: (args) => (
    <Card {...args} className="max-w-sm">
      <CardTitle>Seu saldo</CardTitle>
      <p className="m-0 mb-4 text-text-muted">Conteúdo de exemplo dentro do cartão.</p>
      <Button size="sm">Ação</Button>
    </Card>
  ),
}
