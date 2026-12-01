import type { ReactNode } from 'react'
import { cx } from '../../lib/cx'

export type BadgeTone = 'neutral' | 'accent' | 'warning' | 'danger' | 'success'

export interface BadgeProps {
  tone?: BadgeTone
  children: ReactNode
  className?: string
}

const stampShape = 'inline-flex -rotate-2 items-center rounded-full border-2 border-dashed px-3 py-1'
const stampText = 'text-xs font-extrabold uppercase tracking-wider'

const toneClasses: Record<BadgeTone, string> = {
  neutral: 'border-border bg-surface text-text',
  accent: 'border-border bg-accent text-on-accent',
  warning: 'border-warning bg-surface text-text',
  danger: 'border-danger bg-surface text-danger',
  success: 'border-success bg-surface text-success',
}

/** A seal inspired by the loyalty-card stamps ("Esgotado", "Sob encomenda"). */
export function Badge({ tone = 'neutral', className, children }: BadgeProps) {
  return <span className={cx(stampShape, stampText, toneClasses[tone], className)}>{children}</span>
}
