import type { Decorator, Preview } from '@storybook/react-vite'
import { I18nProvider } from 'react-aria-components'
import '../src/styles/globals.css'

/** Applies the theme chosen in the toolbar through data-theme on <html>, which is what tokens.css expects. */
const withTheme: Decorator = (Story, context) => {
  document.documentElement.dataset.theme = context.globals.theme === 'dark' ? 'dark' : 'light'
  return (
    <div className="min-h-full bg-bg p-6 text-text">
      <Story />
    </div>
  )
}

/** Same locale as the app (app/App.tsx), so dates and numbers in stories appear in pt-BR. */
const withPtBrLocale: Decorator = (Story) => (
  <I18nProvider locale="pt-BR">
    <Story />
  </I18nProvider>
)

const preview: Preview = {
  decorators: [withTheme, withPtBrLocale],
  globalTypes: {
    theme: {
      description: 'Tema',
      toolbar: {
        title: 'Tema',
        icon: 'mirror',
        items: [
          { value: 'light', title: 'Claro' },
          { value: 'dark', title: 'Escuro' },
        ],
        dynamicTitle: true,
      },
    },
  },
  initialGlobals: { theme: 'light' },
  parameters: {
    layout: 'fullscreen',
    controls: { matchers: { date: /Date$/i } },
  },
}

export default preview
