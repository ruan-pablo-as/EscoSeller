import type { Ref } from 'react'
import {
  composeRenderProps,
  FieldError,
  Label,
  Text,
  TextArea,
  TextField as AriaTextField,
  type TextFieldProps as AriaTextFieldProps,
} from 'react-aria-components'
import { cx } from '../../lib/cx'
import { fieldDescription, fieldError, fieldInput, fieldLabel } from './fieldStyle'

export interface TextAreaFieldProps extends Omit<AriaTextFieldProps, 'children'> {
  label: string
  description?: string
  errorMessage?: string
  placeholder?: string
  /** Lines shown before the text starts to scroll. */
  rows?: number
  inputRef?: Ref<HTMLTextAreaElement>
}

/** A text field with several lines, such as the description of a product. */
export function TextAreaField({
  label,
  description,
  errorMessage,
  placeholder,
  rows = 4,
  inputRef,
  className,
  ...props
}: TextAreaFieldProps) {
  return (
    <AriaTextField
      {...props}
      className={composeRenderProps(className, (customClassName) => cx('flex flex-col gap-1', customClassName))}
    >
      <Label className={fieldLabel}>{label}</Label>
      <TextArea ref={inputRef} rows={rows} placeholder={placeholder} className={cx(fieldInput, 'resize-y py-3')} />
      {description && (
        <Text slot="description" className={fieldDescription}>
          {description}
        </Text>
      )}
      <FieldError className={fieldError}>{errorMessage}</FieldError>
    </AriaTextField>
  )
}
