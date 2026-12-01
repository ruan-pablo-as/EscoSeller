import type { Meta, StoryObj } from '@storybook/react-vite'
import { Button } from './Button'

const meta = {
  title: 'UI/Button',
  component: Button,
  args: { children: 'Adicionar ao carrinho', variant: 'primary', size: 'md' },
  argTypes: {
    variant: { control: 'inline-radio', options: ['primary', 'accent', 'secondary', 'ghost', 'danger'] },
    size: { control: 'inline-radio', options: ['sm', 'md'] },
  },
} satisfies Meta<typeof Button>

export default meta
type Story = StoryObj<typeof meta>

export const Primary: Story = {}
export const Accent: Story = { args: { variant: 'accent', children: 'Copiar Pix' } }
export const Secondary: Story = { args: { variant: 'secondary', children: 'Voltar' } }
export const Ghost: Story = { args: { variant: 'ghost', children: 'Ver mais' } }
export const Danger: Story = { args: { variant: 'danger', children: 'Cancelar pedido' } }
export const Small: Story = { args: { size: 'sm' } }
export const Disabled: Story = { args: { isDisabled: true, children: 'Esgotado' } }

export const AllVariants: Story = {
  render: (args) => (
    <div className="flex flex-wrap gap-4">
      <Button {...args} variant="primary">Primário</Button>
      <Button {...args} variant="accent">Destaque</Button>
      <Button {...args} variant="secondary">Secundário</Button>
      <Button {...args} variant="ghost">Discreto</Button>
      <Button {...args} variant="danger">Perigo</Button>
    </div>
  ),
}
