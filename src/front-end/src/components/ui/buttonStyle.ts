import { cx } from '../../lib/cx'

export type ButtonVariant = 'primary' | 'accent' | 'secondary' | 'ghost' | 'danger'
export type ButtonSize = 'sm' | 'md'

const layout = 'inline-flex items-center justify-center gap-2 rounded-control border-2 font-extrabold select-none'
const interaction = 'cursor-pointer outline-none transition-[transform,box-shadow,background-color] duration-100'
const focusRing = 'data-[focus-visible]:ring-4 data-[focus-visible]:ring-focus-ring'
const pressedEffect =
  'data-[pressed]:translate-x-(--stamp-offset) data-[pressed]:translate-y-(--stamp-offset) data-[pressed]:shadow-none'
const disabledState = 'data-[disabled]:cursor-not-allowed data-[disabled]:opacity-50 data-[disabled]:shadow-none'

const variantClasses: Record<ButtonVariant, string> = {
  primary: 'border-border bg-primary text-on-primary shadow-stamp data-[hovered]:bg-primary-hover',
  accent: 'border-border bg-accent text-on-accent shadow-stamp',
  secondary: 'border-border bg-surface text-text shadow-stamp data-[hovered]:bg-bg',
  ghost: 'border-transparent bg-transparent text-text data-[hovered]:bg-surface',
  danger: 'border-border bg-danger text-on-danger shadow-stamp',
}

// Both sizes keep the 44px minimum touch target (min-h-11), RNF-04.
const sizeClasses: Record<ButtonSize, string> = {
  sm: 'min-h-11 px-4 text-sm',
  md: 'min-h-12 px-6 text-base',
}

/** The look of a button, shared by Button and ButtonLink (a link that looks like a button). */
export function buttonStyle(variant: ButtonVariant, size: ButtonSize): string {
  return cx(layout, interaction, focusRing, pressedEffect, disabledState, variantClasses[variant], sizeClasses[size])
}
