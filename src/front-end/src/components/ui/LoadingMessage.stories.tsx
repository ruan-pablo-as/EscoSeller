import type { Meta, StoryObj } from '@storybook/react-vite'
import { LoadingMessage } from './LoadingMessage'

const meta = {
  title: 'UI/LoadingMessage',
  component: LoadingMessage,
  args: { children: 'Carregando…' },
} satisfies Meta<typeof LoadingMessage>

export default meta
type Story = StoryObj<typeof meta>

export const Default: Story = {}
