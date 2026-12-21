import type { Meta, StoryObj } from '@storybook/react-vite'
import { Button } from './Button'
import { EmptyState } from './EmptyState'

const meta = {
  title: 'UI/EmptyState',
  component: EmptyState,
  args: {
    title: 'Nenhum produto ainda',
    children: 'Cadastre o primeiro: ele nasce como rascunho e só aparece para os clientes depois que você publicar.',
    action: <Button>Novo produto</Button>,
  },
} satisfies Meta<typeof EmptyState>

export default meta
type Story = StoryObj<typeof meta>

export const Default: Story = {}
export const TitleOnly: Story = { args: { children: undefined, action: undefined } }
