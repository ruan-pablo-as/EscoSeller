import { type ReactNode, useState } from 'react'
import { Alert, Button } from '../../components/ui'

export interface OutOfDateAlertProps {
  /** The message of the API (D-82). */
  message: string
  /** Fetches the product again. Resolves false when it could not be fetched now. */
  onReload: () => Promise<boolean>
  /** What reloading does to what was typed, when the page has something typed. */
  children?: ReactNode
}

/** D-82: the product changed after this page loaded it. Reloading brings its newest version before trying again. */
export function OutOfDateAlert({ message, onReload, children }: OutOfDateAlertProps) {
  const [isReloading, setIsReloading] = useState(false)
  const [couldNotReload, setCouldNotReload] = useState(false)

  async function reload() {
    setIsReloading(true)
    const wasReloaded = await onReload()
    setIsReloading(false)
    setCouldNotReload(!wasReloaded)
  }

  return (
    <Alert tone="warning">
      <p className="m-0">{message}</p>
      {children}
      {couldNotReload && <p className="m-0 mt-1 font-bold">Não foi possível recarregar agora. Tente de novo.</p>}
      <Button variant="secondary" size="sm" onPress={reload} isPending={isReloading} className="mt-3">
        Recarregar dados
      </Button>
    </Alert>
  )
}
