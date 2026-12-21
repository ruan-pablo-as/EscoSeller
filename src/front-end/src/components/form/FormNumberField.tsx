import { type Control, type FieldPath, type FieldValues, useController } from 'react-hook-form'
import { NumberField, type NumberFieldProps } from '../ui'

export interface FormNumberFieldProps<Values extends FieldValues>
  extends Omit<NumberFieldProps, 'name' | 'value' | 'onChange' | 'onBlur' | 'inputRef' | 'isInvalid' | 'errorMessage'> {
  name: FieldPath<Values>
  control: Control<Values>
}

/**
 * The ui NumberField connected to a React Hook Form field. An empty field holds NaN, which z.number() refuses with
 * the message of the schema, e.g. "Informe o preço.".
 */
export function FormNumberField<Values extends FieldValues>({ name, control, ...props }: FormNumberFieldProps<Values>) {
  const { field, fieldState } = useController({ name, control })

  return (
    <NumberField
      {...props}
      name={field.name}
      value={field.value ?? Number.NaN}
      onChange={field.onChange}
      onBlur={field.onBlur}
      inputRef={field.ref}
      isInvalid={fieldState.invalid}
      errorMessage={fieldState.error?.message}
      validationBehavior="aria"
    />
  )
}
