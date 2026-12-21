import type { ReactNode } from 'react'

export interface EmptyStateProps {
  title: string
  /** Why the list is empty or what happens next. */
  children?: ReactNode
  /** The next step, usually a button. */
  action?: ReactNode
}

/** What a list shows while it has nothing, e.g. "Nenhum produto ainda" with the button to add the first one. */
export function EmptyState({ title, children, action }: EmptyStateProps) {
  return (
    <div className="flex flex-col items-center gap-3 rounded-card border-2 border-dashed border-border-subtle px-5 py-10 text-center">
      <p className="m-0 font-display text-xl leading-tight">{title}</p>
      {children && <div className="max-w-sm text-text-muted">{children}</div>}
      {action}
    </div>
  )
}
