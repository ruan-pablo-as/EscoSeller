import type { ReactNode } from 'react'
import { brand } from '../../lib/brand'

export interface AppHeaderProps {
  subtitle?: string
  children?: ReactNode
}

export function AppHeader({ subtitle, children }: AppHeaderProps) {
  return (
    <header className="flex items-center justify-between gap-4 border-b-2 border-border bg-surface px-5 py-3">
      <div className="flex min-w-0 items-center gap-3">
        <img src={brand.asset('logo-circular.webp')} alt="" width={40} height={40} />
        <div className="min-w-0">
          <p className="m-0 font-display text-lg leading-tight">{brand.name}</p>
          {subtitle && <p className="m-0 truncate text-sm text-text-muted">{subtitle}</p>}
        </div>
      </div>
      {children}
    </header>
  )
}
