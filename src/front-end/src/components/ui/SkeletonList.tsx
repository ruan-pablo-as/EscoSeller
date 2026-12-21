export interface SkeletonListProps {
  /** Read by screen readers in place of the gray boxes, e.g. "Carregando produtos…". */
  label: string
  rows?: number
}

/** Gray boxes where a list is still loading (docs/06), so the page does not jump when the data arrives. */
export function SkeletonList({ label, rows = 3 }: SkeletonListProps) {
  return (
    <div role="status" className="flex flex-col gap-3">
      <span className="sr-only">{label}</span>
      {Array.from({ length: rows }, (_, index) => (
        <div
          key={index}
          aria-hidden
          className="h-20 animate-pulse rounded-card bg-border-subtle motion-reduce:animate-none"
        />
      ))}
    </div>
  )
}
