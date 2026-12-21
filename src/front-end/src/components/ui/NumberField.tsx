import type { Ref } from 'react'
import {
  composeRenderProps,
  FieldError,
  Input,
  Label,
  NumberField as AriaNumberField,
  type NumberFieldProps as AriaNumberFieldProps,
  Text,
} from 'react-aria-components'
import { cx } from '../../lib/cx'
import { fieldDescription, fieldError, fieldInput, fieldLabel } from './fieldStyle'

export interface NumberFieldProps extends Omit<AriaNumberFieldProps, 'children'> {
  label: string
  description?: string
  errorMessage?: string
  placeholder?: string
  inputRef?: Ref<HTMLInputElement>
}

/**
 * A field for numbers written the Brazilian way ("1.234,56"); formatOptions turns it into a money or a whole-number
 * field. The value is a number, or NaN while the field is empty, and it changes only when the person leaves the field
 * or presses Enter. The mouse wheel does not change it, so scrolling the page never changes a price by accident.
 */
export function NumberField({
  label,
  description,
  errorMessage,
  placeholder,
  inputRef,
  className,
  ...props
}: NumberFieldProps) {
  return (
    <AriaNumberField
      isWheelDisabled
      {...props}
      className={composeRenderProps(className, (customClassName) => cx('flex flex-col gap-1', customClassName))}
    >
      <Label className={fieldLabel}>{label}</Label>
      <Input ref={inputRef} placeholder={placeholder} className={fieldInput} />
      {description && (
        <Text slot="description" className={fieldDescription}>
          {description}
        </Text>
      )}
      <FieldError className={fieldError}>{errorMessage}</FieldError>
    </AriaNumberField>
  )
}
