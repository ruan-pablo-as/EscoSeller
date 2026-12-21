import type { Meta, StoryObj } from '@storybook/react-vite'
import { fn } from 'storybook/test'
import { OutOfDateAlert } from './OutOfDateAlert'

/** Used by the status and the data of the product page when the API answers 409 (D-82). */
const meta = {
  title: 'Features/Admin products/OutOfDateAlert',
  component: OutOfDateAlert,
  args: {
    message: 'Os dados mudaram depois que você abriu esta página. Recarregue e confira antes de salvar.',
    onReload: fn(async () => true),
  },
  decorators: [(Story) => <div className="max-w-xl"><Story /></div>],
} satisfies Meta<typeof OutOfDateAlert>

export default meta
type Story = StoryObj<typeof meta>

export const Default: Story = {}

/** On the data of the product, where reloading replaces what was typed. */
export const WithSomethingTyped: Story = {
  args: { children: <p className="m-0 mt-1">Ao recarregar, o que você digitou aqui dá lugar aos dados atuais.</p> },
}

/** Pressing "Recarregar dados" shows that the reload did not work. */
export const ReloadDoesNotWork: Story = {
  args: { onReload: fn(async () => false) },
}
