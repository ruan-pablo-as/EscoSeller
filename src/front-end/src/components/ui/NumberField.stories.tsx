import type { Meta, StoryObj } from '@storybook/react-vite'
import { NumberField } from './NumberField'

const meta = {
  title: 'UI/NumberField',
  component: NumberField,
  args: { label: 'Preço', formatOptions: { style: 'currency', currency: 'BRL' }, minValue: 0, defaultValue: 12.5 },
  decorators: [(Story) => <div className="max-w-sm"><Story /></div>],
} satisfies Meta<typeof NumberField>

export default meta
type Story = StoryObj<typeof meta>

export const Price: Story = {}
export const WholeNumber: Story = {
  args: {
    label: 'Quantas unidades estão livres para venda agora?',
    formatOptions: { maximumFractionDigits: 0 },
    defaultValue: undefined,
    placeholder: '0',
    description: 'Sem contar as que já são de pedidos.',
  },
}
export const Invalid: Story = { args: { defaultValue: undefined, isInvalid: true, errorMessage: 'Informe o preço.' } }
export const Disabled: Story = { args: { isDisabled: true } }
