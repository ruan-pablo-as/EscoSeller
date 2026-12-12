import { Link as AriaLink, type LinkProps as AriaLinkProps, composeRenderProps } from 'react-aria-components'
import { cx } from '../../lib/cx'
import { buttonStyle, type ButtonSize, type ButtonVariant } from './buttonStyle'

export interface ButtonLinkProps extends AriaLinkProps {
  variant?: ButtonVariant
  size?: ButtonSize
}

/** Goes to another page but looks like a button, e.g. "Entrar" on the landing page. */
export function ButtonLink({ variant = 'primary', size = 'md', className, ...props }: ButtonLinkProps) {
  return (
    <AriaLink
      {...props}
      className={composeRenderProps(className, (customClassName) => cx(buttonStyle(variant, size), 'no-underline', customClassName))}
    />
  )
}
