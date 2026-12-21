import { useMatch } from 'react-router'
import { ButtonLink } from '../../components/ui'
import { cx } from '../../lib/cx'
import { ADMIN_PRODUCTS_ROUTE } from '../admin-products'

interface Section {
  href: string
  label: string
  /** Whether the pages below it, like /admin/products/new, also belong to it. */
  includesSubpages: boolean
}

// The other sections of docs/06 (Calendário, Pedidos, Clientes, Financeiro, Configurações) arrive in the next phases.
const SECTIONS: Section[] = [
  { href: '/admin', label: 'Painel', includesSubpages: false },
  { href: ADMIN_PRODUCTS_ROUTE, label: 'Produtos', includesSubpages: true },
]

const bottomBar = 'sticky bottom-0 border-t-2 border-border bg-surface'
const sideColumn = 'md:order-first md:static md:w-52 md:shrink-0 md:border-t-0 md:border-r-2'

/** The sections of the owner panel (docs/06): a bar at the bottom on the phone, a column on the left on bigger screens. */
export function AdminNav() {
  return (
    <nav aria-label="Seções do painel" className={cx(bottomBar, sideColumn)}>
      <ul className="m-0 flex list-none justify-around gap-2 p-2 md:flex-col md:justify-start md:p-4">
        {SECTIONS.map((section) => (
          <li key={section.href}>
            <AdminNavLink section={section} />
          </li>
        ))}
      </ul>
    </nav>
  )
}

function AdminNavLink({ section }: { section: Section }) {
  const isCurrent = useMatch({ path: section.href, end: !section.includesSubpages }) !== null

  return (
    <ButtonLink
      href={section.href}
      variant="ghost"
      size="sm"
      aria-current={isCurrent ? 'page' : undefined}
      className="w-full md:justify-start data-[current]:border-border data-[current]:bg-bg"
    >
      {section.label}
    </ButtonLink>
  )
}
