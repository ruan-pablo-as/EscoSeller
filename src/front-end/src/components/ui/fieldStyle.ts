import { cx } from '../../lib/cx'

/** The look shared by the fields people type in (TextField, TextAreaField, NumberField), so they all match. */
export const fieldLabel = 'text-sm font-extrabold text-text'
export const fieldDescription = 'text-sm text-text-muted'
export const fieldError = 'text-sm font-bold text-danger'
export const fieldInput = cx(
  'min-h-12 rounded-control border-2 border-border bg-surface px-4 text-base text-text outline-none',
  'placeholder:text-text-muted',
  'data-[focused]:ring-4 data-[focused]:ring-focus-ring',
  'data-[invalid]:border-danger',
  'data-[disabled]:opacity-50',
)
