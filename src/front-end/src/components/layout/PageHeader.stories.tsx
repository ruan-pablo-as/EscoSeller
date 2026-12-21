import type { Meta, StoryObj } from '@storybook/react-vite'
import { Badge, ButtonLink } from '../ui'
import { PageHeader } from './PageHeader'

const meta = {
  title: 'Layout/PageHeader',
  component: PageHeader,
  args: { title: 'Produtos' },
} satisfies Meta<typeof PageHeader>

export default meta
type Story = StoryObj<typeof meta>

export const TitleOnly: Story = {}
export const WithActions: Story = {
  args: {
    actions: (
      <>
        <ButtonLink href="#" variant="secondary">Lançar produção</ButtonLink>
        <ButtonLink href="#">Novo produto</ButtonLink>
      </>
    ),
  },
}
export const WithBackLinkAndBadges: Story = {
  args: {
    title: 'Cookie Red Velvet',
    back: { href: '#', label: 'Produtos' },
    badges: <Badge tone="success">À venda</Badge>,
    children: 'EC001 · R$ 12,50',
  },
}
