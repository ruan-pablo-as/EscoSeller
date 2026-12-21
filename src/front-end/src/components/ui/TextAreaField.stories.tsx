import type { Meta, StoryObj } from '@storybook/react-vite'
import { TextAreaField } from './TextAreaField'

const meta = {
  title: 'UI/TextAreaField',
  component: TextAreaField,
  args: { label: 'Descrição', placeholder: 'Do que é feito, como guardar…' },
  decorators: [(Story) => <div className="max-w-sm"><Story /></div>],
} satisfies Meta<typeof TextAreaField>

export default meta
type Story = StoryObj<typeof meta>

export const Default: Story = {}
export const WithDescription: Story = { args: { description: 'Aparece para os clientes na vitrine.' } }
export const Invalid: Story = {
  args: { defaultValue: 'Massa amanteigada…', isInvalid: true, errorMessage: 'Use no máximo 1000 caracteres.' },
}
export const Disabled: Story = { args: { isDisabled: true, defaultValue: 'Campo bloqueado' } }
