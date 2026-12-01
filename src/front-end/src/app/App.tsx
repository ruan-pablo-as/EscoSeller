import { useEffect } from 'react'
import { I18nProvider } from 'react-aria-components'
import { brand } from '../lib/brand'
import { HomePage } from '../pages/HomePage'

export function App() {
  useEffect(() => {
    document.title = brand.name
  }, [])

  return (
    <I18nProvider locale="pt-BR">
      <HomePage />
    </I18nProvider>
  )
}
