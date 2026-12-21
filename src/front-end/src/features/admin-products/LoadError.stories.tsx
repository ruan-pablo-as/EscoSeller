import type { Meta, StoryObj } from '@storybook/react-vite'
import { fn } from 'storybook/test'
import { LoadError } from './LoadError'

/** Used by the product list, the product page, the stock history and the production screen. */
const meta = {
  title: 'Features/Admin products/LoadError',
  component: LoadError,
  args: { children: 'Não foi possível carregar os produtos.', onRetry: fn() },
  decorators: [(Story) => <div className="max-w-xl"><Story /></div>],
} satisfies Meta<typeof LoadError>

export default meta
type Story = StoryObj<typeof meta>

export const Default: Story = {}
