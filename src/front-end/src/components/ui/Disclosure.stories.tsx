import type { Meta, StoryObj } from '@storybook/react-vite'
import { Disclosure } from './Disclosure'

const meta = {
  title: 'UI/Disclosure',
  component: Disclosure,
  args: {
    title: 'Descontinuados (2)',
    children: <p className="m-0">Brownie de Nutella · Cookie de Pistache</p>,
  },
} satisfies Meta<typeof Disclosure>

export default meta
type Story = StoryObj<typeof meta>

export const Closed: Story = {}
export const Open: Story = { args: { defaultExpanded: true } }
