import type { ReactNode } from 'react'
import { Link } from '../ui'

export interface PageHeaderProps {
  title: string
  /** The page one level up, such as the product list on the page of a product. */
  back?: { href: string; label: string }
  /** Seals next to the title, such as the status of a product. */
  badges?: ReactNode
  /** The main actions of the page, such as "Novo produto". */
  actions?: ReactNode
  /** A short explanation below the title. */
  children?: ReactNode
}

/** The top of a page inside the logged-in area: the way back, the title (the page's h1) and the main actions. */
export function PageHeader({ title, back, badges, actions, children }: PageHeaderProps) {
  return (
    <header className="mb-6 flex flex-col gap-3">
      {back && (
        <Link href={back.href} className="self-start text-sm">
          <span aria-hidden>← </span>
          {back.label}
        </Link>
      )}
      <div className="flex flex-wrap items-center justify-between gap-3">
        <div className="flex flex-wrap items-center gap-3">
          <h1 className="m-0 font-display text-3xl leading-tight">{title}</h1>
          {badges}
        </div>
        {actions && <div className="flex w-full flex-col gap-3 sm:w-auto sm:flex-row sm:flex-wrap">{actions}</div>}
      </div>
      {children && <div className="text-text-muted">{children}</div>}
    </header>
  )
}
