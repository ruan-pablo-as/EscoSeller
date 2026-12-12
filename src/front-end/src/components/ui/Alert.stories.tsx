import type { Meta, StoryObj } from '@storybook/react-vite'
import { Alert } from './Alert'

const meta = {
  title: 'UI/Alert',
  component: Alert,
  args: { tone: 'info', children: 'Enviamos um link para o seu e-mail. Se não chegar, olhe o spam.' },
  argTypes: { tone: { control: 'inline-radio', options: ['info', 'success', 'warning', 'danger'] } },
} satisfies Meta<typeof Alert>

export default meta
type Story = StoryObj<typeof meta>

export const Info: Story = {}
export const Success: Story = { args: { tone: 'success', children: 'Dados salvos.' } }
export const Warning: Story = { args: { tone: 'warning', children: 'A loja precisa confirmar o seu cadastro.' } }
export const Danger: Story = { args: { tone: 'danger', children: 'E-mail ou senha incorretos.' } }
