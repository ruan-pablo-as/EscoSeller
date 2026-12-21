import { type Control, type FieldPath, type FieldValues, useController } from 'react-hook-form'
import { TextAreaField, type TextAreaFieldProps } from '../ui'

export interface FormTextAreaFieldProps<Values extends FieldValues>
  extends Omit<TextAreaFieldProps, 'name' | 'value' | 'onChange' | 'onBlur' | 'inputRef' | 'isInvalid' | 'errorMessage'> {
  name: FieldPath<Values>
  control: Control<Values>
}

/** The ui TextAreaField connected to a React Hook Form field, the same way as FormTextField. */
export function FormTextAreaField<Values extends FieldValues>({ name, control, ...props }: FormTextAreaFieldProps<Values>) {
  const { field, fieldState } = useController({ name, control })

  return (
    <TextAreaField
      {...props}
      name={field.name}
      value={field.value ?? ''}
      onChange={field.onChange}
      onBlur={field.onBlur}
      inputRef={field.ref}
      isInvalid={fieldState.invalid}
      errorMessage={fieldState.error?.message}
      validationBehavior="aria"
    />
  )
}
