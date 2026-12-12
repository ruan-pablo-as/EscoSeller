import type { Meta, StoryObj } from '@storybook/react-vite'
import { CenteredPage } from './CenteredPage'

const meta = {
  title: 'Layout/CenteredPage',
  component: CenteredPage,
  args: {
    title: 'Entrar',
    children: <p className="m-0">O formulário da página fica aqui.</p>,
  },
} satisfies Meta<typeof CenteredPage>

export default meta
type Story = StoryObj<typeof meta>

export const Default: Story = {}
