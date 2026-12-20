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

export interface TextFieldProps extends Omit<AriaTextFieldProps, 'children'> {
  label: string
  description?: string
  errorMessage?: string
  placeholder?: string
  inputRef?: Ref<HTMLInputElement>
}

const inputBox = 'min-h-12 rounded-control border-2 border-border bg-surface px-4 text-base text-text outline-none'
const inputStates = cx(
  'placeholder:text-text-muted',
  'data-[focused]:ring-4 data-[focused]:ring-focus-ring',
  'data-[invalid]:border-danger',
  'data-[disabled]:opacity-50',
)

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
      <Label className="text-sm font-extrabold text-text">{label}</Label>
      <Input ref={inputRef} placeholder={placeholder} className={cx(inputBox, inputStates)} />
      {description && (
        <Text slot="description" className="text-sm text-text-muted">
          {description}
        </Text>
      )}
      <FieldError className="text-sm font-bold text-danger">{errorMessage}</FieldError>
    </AriaTextField>
  )
}
