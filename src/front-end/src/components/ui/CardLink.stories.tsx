import type { Meta, StoryObj } from '@storybook/react-vite'
import { Badge } from './Badge'
import { CardLink } from './CardLink'

const meta = {
  title: 'UI/CardLink',
  component: CardLink,
  args: {
    href: '#',
    children: (
      <span className="flex flex-wrap items-center justify-between gap-2">
        <span className="flex flex-col">
          <span className="text-lg font-extrabold">Cookie Red Velvet</span>
          <span className="text-sm text-text-muted">EC001 · R$ 12,50 · 24 unidades</span>
        </span>
        <Badge tone="success">À venda</Badge>
      </span>
    ),
  },
  decorators: [(Story) => <div className="max-w-xl"><Story /></div>],
} satisfies Meta<typeof CardLink>

export default meta
type Story = StoryObj<typeof meta>

export const Default: Story = {}
