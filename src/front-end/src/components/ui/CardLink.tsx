import { Link as AriaLink, type LinkProps as AriaLinkProps, composeRenderProps } from 'react-aria-components'
import { cx } from '../../lib/cx'

export type CardLinkProps = AriaLinkProps

const look = 'block rounded-card border-2 border-border bg-surface p-4 text-text no-underline shadow-stamp'
const interaction = cx(
  'cursor-pointer outline-none transition-[transform,box-shadow] duration-100',
  'data-[hovered]:bg-bg data-[focus-visible]:ring-4 data-[focus-visible]:ring-focus-ring',
)
const pressedEffect =
  'data-[pressed]:translate-x-(--stamp-offset) data-[pressed]:translate-y-(--stamp-offset) data-[pressed]:shadow-none'

/** A card that opens another page, such as a product in the owner's list: the whole card is the link. */
export function CardLink({ className, ...props }: CardLinkProps) {
  return (
    <AriaLink
      {...props}
      className={composeRenderProps(className, (customClassName) => cx(look, interaction, pressedEffect, customClassName))}
    />
  )
}
