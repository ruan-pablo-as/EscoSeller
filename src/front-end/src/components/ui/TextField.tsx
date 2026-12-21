import type { Ref } from 'react'
import {
  composeRenderProps,
  FieldError,
  Input,
  Label,
  Text,
  TextField as AriaTextField,
  type TextFieldProps as AriaTextFieldProps,
} from 'react-aria-components'
import { cx } from '../../lib/cx'
import { fieldDescription, fieldError, fieldInput, fieldLabel } from './fieldStyle'

export interface TextFieldProps extends Omit<AriaTextFieldProps, 'children'> {
  label: string
  description?: string
  errorMessage?: string
  placeholder?: string
  inputRef?: Ref<HTMLInputElement>
}

export function TextField({
  label,
  description,
  errorMessage,
  placeholder,
  inputRef,
  className,
  ...props
}: TextFieldProps) {
  return (
    <AriaTextField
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
    </AriaTextField>
  )
}
