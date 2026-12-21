import { useId } from 'react'
import {
  Checkbox as AriaCheckbox,
  type CheckboxProps as AriaCheckboxProps,
  composeRenderProps,
} from 'react-aria-components'
import { cx } from '../../lib/cx'

export interface CheckboxProps extends Omit<AriaCheckboxProps, 'children'> {
  label: string
  /** Shown below the label and read after it by screen readers. */
  description?: string
}

const row = 'group flex min-h-11 cursor-pointer items-center gap-3 text-base font-extrabold text-text'
const disabledState = 'data-[disabled]:cursor-not-allowed data-[disabled]:opacity-50'
const box = cx(
  'flex size-7 shrink-0 items-center justify-center rounded-md border-2 border-border',
  'group-data-[focus-visible]:ring-4 group-data-[focus-visible]:ring-focus-ring',
)

export function Checkbox({ label, description, className, ...props }: CheckboxProps) {
  const descriptionId = useId()

  return (
    <div className="flex flex-col gap-1">
      <AriaCheckbox
        {...props}
        aria-describedby={description ? descriptionId : undefined}
        className={composeRenderProps(className, (customClassName) => cx(row, disabledState, customClassName))}
      >
        {({ isSelected }) => (
          <>
            <span aria-hidden className={cx(box, isSelected ? 'bg-primary text-on-primary' : 'bg-surface text-transparent')}>
              <svg viewBox="0 0 18 18" className="size-4" fill="none" stroke="currentColor" strokeWidth={3}>
                <polyline points="3 9.5 7.5 14 15 4" />
              </svg>
            </span>
            {label}
          </>
        )}
      </AriaCheckbox>
      {description && (
        <p id={descriptionId} className="m-0 pl-10 text-sm text-text-muted">
          {description}
        </p>
      )}
    </div>
  )
}
