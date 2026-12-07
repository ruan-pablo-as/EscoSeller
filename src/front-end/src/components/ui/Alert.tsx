import type { ReactNode } from 'react'
import { cx } from '../../lib/cx'

export type AlertTone = 'info' | 'success' | 'warning' | 'danger'

export interface AlertProps {
  tone?: AlertTone
  children: ReactNode
  className?: string
}

const box = 'rounded-control border-2 border-l-8 bg-surface px-4 py-3 text-sm text-text'

const toneClasses: Record<AlertTone, string> = {
  info: 'border-info',
  success: 'border-success',
  warning: 'border-warning',
  danger: 'border-danger',
}

/**
 * A message about the page, such as a form error or "check your e-mail". Errors are announced right away by screen
 * readers (role "alert"); the other tones politely (role "status").
 */
export function Alert({ tone = 'info', className, children }: AlertProps) {
  const role = tone === 'danger' ? 'alert' : 'status'
  return (
    <div role={role} className={cx(box, toneClasses[tone], className)}>
      {children}
    </div>
  )
}
