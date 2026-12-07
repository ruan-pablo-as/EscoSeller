import { Link as AriaLink, type LinkProps as AriaLinkProps, composeRenderProps } from 'react-aria-components'
import { cx } from '../../lib/cx'

export type LinkProps = AriaLinkProps

const look = 'font-extrabold text-text underline decoration-2 underline-offset-4 cursor-pointer'
const focusRing = 'rounded-sm outline-none data-[focus-visible]:ring-4 data-[focus-visible]:ring-focus-ring'
const hoverState = 'data-[hovered]:text-primary'

/** A text link. Inside the app, the router opens the page without reloading (RouterProvider in app/RootLayout.tsx). */
export function Link({ className, ...props }: LinkProps) {
  return (
    <AriaLink
      {...props}
      className={composeRenderProps(className, (customClassName) => cx(look, focusRing, hoverState, customClassName))}
    />
  )
}
