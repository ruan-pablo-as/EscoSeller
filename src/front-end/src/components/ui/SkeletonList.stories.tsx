import type { Meta, StoryObj } from '@storybook/react-vite'
import { SkeletonList } from './SkeletonList'

const meta = {
  title: 'UI/SkeletonList',
  component: SkeletonList,
  args: { label: 'Carregando produtos…' },
} satisfies Meta<typeof SkeletonList>

export default meta
type Story = StoryObj<typeof meta>

export const Default: Story = {}
export const TwoRows: Story = { args: { rows: 2 } }
