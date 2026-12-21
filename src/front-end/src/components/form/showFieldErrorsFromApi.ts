import type { FieldPath, FieldValues, UseFormSetError } from 'react-hook-form'
import { ApiError } from '../../lib/apiClient'

/**
 * Shows the messages of a 400 from the API next to their fields (docs/05) and moves the focus to the first of them,
 * in the order the fields appear on the screen.
 *
 * @returns false when the error has no message for these fields, so the form shows it in an Alert instead.
 */
export function showFieldErrorsFromApi<Values extends FieldValues>(
  error: unknown,
  fieldsInScreenOrder: readonly FieldPath<Values>[],
  setError: UseFormSetError<Values>,
): boolean {
  if (!(error instanceof ApiError)) {
    return false
  }

  let wasShownOnAField = false
  for (const field of fieldsInScreenOrder) {
    const message = error.fieldError(field)
    if (message) {
      const isFirstError = !wasShownOnAField
      setError(field, { message }, { shouldFocus: isFirstError })
      wasShownOnAField = true
    }
  }
  return wasShownOnAField
}
