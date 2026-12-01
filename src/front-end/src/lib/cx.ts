type ClassName = string | false | null | undefined

/** Joins CSS class names and skips empty ones: cx('card', isSelected && 'selected') */
export function cx(...classNames: ClassName[]): string {
  return classNames.filter(Boolean).join(' ')
}
