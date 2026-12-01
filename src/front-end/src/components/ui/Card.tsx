import type { HTMLAttributes, ReactNode } from 'react'
import { cx } from '../../lib/cx'

export interface CardProps extends HTMLAttributes<HTMLElement> {
  children: ReactNode
}

export interface CardTitleProps {
  children: ReactNode
}

const brandOutline = 'rounded-card border-2 border-border shadow-stamp'

export function Card({ className, children, ...props }: CardProps) {
  return (
    <section {...props} className={cx(brandOutline, 'bg-surface p-5 text-text', className)}>
      {children}
    </section>
  )
}

export function CardTitle({ children }: CardTitleProps) {
  return <h2 className="m-0 mb-3 font-display text-xl leading-tight">{children}</h2>
}
