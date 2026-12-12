import type { ReactNode } from 'react'
import { brand } from '../../lib/brand'
import { Card } from '../ui'

export interface CenteredPageProps {
  title: string
  children: ReactNode
}

/** Pages outside the logged-in area (login, sign-up, e-mail links): logo, title and one card. */
export function CenteredPage({ title, children }: CenteredPageProps) {
  return (
    <main className="mx-auto flex max-w-md flex-col items-center gap-6 px-5 py-10">
      <img src={brand.asset('logo-circular.webp')} alt={brand.name} width={112} height={112} />
      <Card className="w-full">
        <h1 className="m-0 mb-4 font-display text-2xl leading-tight">{title}</h1>
        {children}
      </Card>
    </main>
  )
}
