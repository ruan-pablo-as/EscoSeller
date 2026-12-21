import type { ReactNode } from 'react'
import { Button, Disclosure as AriaDisclosure, DisclosurePanel, Heading } from 'react-aria-components'
import { cx } from '../../lib/cx'

export interface DisclosureProps {
  /** The text of the button that opens and closes the section. It is also the heading (level 2) of the section. */
  title: string
  children: ReactNode
  defaultExpanded?: boolean
}

const trigger = cx(
  'flex min-h-11 w-full cursor-pointer items-center gap-2 rounded-control px-2 text-left text-lg font-extrabold text-text',
  'outline-none data-[hovered]:bg-surface data-[focus-visible]:ring-4 data-[focus-visible]:ring-focus-ring',
)

/** A section that opens with a tap, for what is looked at less often, such as the discontinued products. */
export function Disclosure({ title, children, defaultExpanded = false }: DisclosureProps) {
  return (
    <AriaDisclosure defaultExpanded={defaultExpanded} className="group flex flex-col gap-3">
      <Heading level={2} className="m-0">
        <Button slot="trigger" className={trigger}>
          <svg
            aria-hidden
            viewBox="0 0 16 16"
            className="size-4 shrink-0 transition-transform group-data-[expanded]:rotate-90 motion-reduce:transition-none"
            fill="none"
            stroke="currentColor"
            strokeWidth={2.5}
          >
            <polyline points="6 3 11 8 6 13" />
          </svg>
          {title}
        </Button>
      </Heading>
      <DisclosurePanel>{children}</DisclosurePanel>
    </AriaDisclosure>
  )
}
