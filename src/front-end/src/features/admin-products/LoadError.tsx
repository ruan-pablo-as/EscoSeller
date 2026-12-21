import type { ReactNode } from 'react'
import { Alert, Button } from '../../components/ui'

export interface LoadErrorProps {
  /** What could not be loaded. */
  children: ReactNode
  onRetry: () => void
}

/** Data that did not arrive, with the way to try again: the server may be waking up (docs/08). */
export function LoadError({ children, onRetry }: LoadErrorProps) {
  return (
    <div className="flex flex-col items-start gap-3">
      <Alert tone="danger" className="w-full">
        {children}
      </Alert>
      <Button variant="secondary" onPress={onRetry}>
        Tentar de novo
      </Button>
    </div>
  )
}
