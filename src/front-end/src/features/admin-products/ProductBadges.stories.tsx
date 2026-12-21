import type { Meta, StoryObj } from '@storybook/react-vite'
import { ProductBadges } from './ProductBadges'
import { nutellaBrownie, pistachioCookie, potCake, redVelvet } from './testProducts'

/** Used on the product list and on the page of each product. Fictitious products. */
const meta = {
  title: 'Features/Admin products/ProductBadges',
  component: ProductBadges,
  args: { product: redVelvet },
} satisfies Meta<typeof ProductBadges>

export default meta
type Story = StoryObj<typeof meta>

export const OnSale: Story = {}
export const SoldOut: Story = { args: { product: { ...redVelvet, stockQuantity: 0, isSoldOut: true } } }
export const Paused: Story = { args: { product: { ...redVelvet, status: 'inactive' } } }
export const Draft: Story = { args: { product: nutellaBrownie } }
export const MadeToOrder: Story = { args: { product: potCake } }
export const Discontinued: Story = { args: { product: pistachioCookie } }
