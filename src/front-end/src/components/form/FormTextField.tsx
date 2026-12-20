import { type Control, type FieldPath, type FieldValues, useController } from 'react-hook-form'
import { TextField, type TextFieldProps } from '../ui'

export interface FormTextFieldProps<Values extends FieldValues>
  extends Omit<TextFieldProps, 'name' | 'value' | 'onChange' | 'onBlur' | 'inputRef' | 'isInvalid' | 'errorMessage'> {
  name: FieldPath<Values>
  control: Control<Values>
}

/**
 * The ui TextField connected to a React Hook Form field: value, touched state, the Zod error message and the focus on
 * the first invalid field after a submit.
 */
export function FormTextField<Values extends FieldValues>({ name, control, ...props }: FormTextFieldProps<Values>) {
  const { field, fieldState } = useController({ name, control })

  return (
    <TextField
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
