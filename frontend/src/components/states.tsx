import type { ReactNode } from 'react'
import { Button } from '@/components/ui/button'
import { Skeleton } from '@/components/ui/skeleton'
import { cn } from '@/lib/utils'

/** Placeholders shaped like the real cards, so nothing jumps when data arrives. */
export function CardSkeletons({ withLead = false }: { withLead?: boolean }) {
  return (
    <div role="status" aria-label="Loading" className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3 lg:gap-6">
      {Array.from({ length: withLead ? 4 : 6 }, (_, i) => {
        const lead = withLead && i === 0
        return (
          <div
            key={i}
            className={cn(
              'overflow-hidden rounded-card border border-border bg-surface',
              lead && 'sm:col-span-2 lg:col-span-3 lg:grid lg:grid-cols-5',
            )}
          >
            <Skeleton className={cn('aspect-video w-full rounded-none', lead && 'lg:col-span-3')} />
            <div className={cn('flex flex-col gap-3 p-4', lead && 'lg:col-span-2 lg:justify-center lg:p-8')}>
              <Skeleton className="h-4 w-1/2" />
              <Skeleton className="h-6 w-full" />
              <Skeleton className="h-4 w-full" />
              <Skeleton className="h-4 w-3/4" />
            </div>
          </div>
        )
      })}
    </div>
  )
}

function StatePanel({ title, message, children }: { title: string; message: string; children?: ReactNode }) {
  return (
    <div className="flex flex-col items-start gap-3 rounded-card border border-border bg-surface p-6 sm:p-10">
      <h2 className="text-xl font-semibold">{title}</h2>
      <p className="text-fg-muted">{message}</p>
      {children}
    </div>
  )
}

export function EmptyState(props: { title: string; message: string; children?: ReactNode }) {
  return <StatePanel {...props} />
}

export function ErrorState({ title, message, onRetry }: { title: string; message: string; onRetry: () => void }) {
  return (
    <div role="alert">
      <StatePanel title={title} message={message}>
        <Button onClick={onRetry}>Retry</Button>
      </StatePanel>
    </div>
  )
}
