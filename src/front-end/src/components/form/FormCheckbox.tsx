import { type Control, type FieldPath, type FieldValues, useController } from 'react-hook-form'
import { Checkbox, type CheckboxProps } from '../ui'

export interface FormCheckboxProps<Values extends FieldValues>
  extends Omit<CheckboxProps, 'name' | 'isSelected' | 'onChange' | 'onBlur'> {
  name: FieldPath<Values>
  control: Control<Values>
}

/** The ui Checkbox connected to a true/false field of React Hook Form. */
export function FormCheckbox<Values extends FieldValues>({ name, control, ...props }: FormCheckboxProps<Values>) {
  const { field } = useController({ name, control })

  return (
    <Checkbox
      {...props}
      name={field.name}
      isSelected={field.value === true}
      onChange={field.onChange}
      onBlur={field.onBlur}
    />
  )
}
