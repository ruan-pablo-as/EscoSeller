import { Button as AriaButton, type ButtonProps as AriaButtonProps, composeRenderProps } from 'react-aria-components'
import { cx } from '../../lib/cx'
import { buttonStyle, type ButtonSize, type ButtonVariant } from './buttonStyle'

export interface ButtonProps extends AriaButtonProps {
  variant?: ButtonVariant
  size?: ButtonSize
}

export function Button({ variant = 'primary', size = 'md', className, ...props }: ButtonProps) {
  return (
    <AriaButton
      {...props}
      className={composeRenderProps(className, (customClassName) => cx(buttonStyle(variant, size), customClassName))}
    />
  )
}
