import type { ReactNode } from 'react'

export interface LoadingMessageProps {
  children: ReactNode
}

/** Shown while a page waits for data. The status role makes screen readers announce it. */
export function LoadingMessage({ children }: LoadingMessageProps) {
  return (
    <p role="status" className="m-0 p-8 text-center text-text-muted">
      {children}
    </p>
  )
}
