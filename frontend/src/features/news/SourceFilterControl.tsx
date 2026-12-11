import { cn } from '@/lib/utils'
import type { SourceFilter } from '@/services/types'

const options: { value: SourceFilter; label: string }[] = [
  { value: 'all', label: 'All sources' },
  { value: 'spaceflight', label: 'Spaceflight News' },
  { value: 'hackernews', label: 'Hacker News' },
]

export function SourceFilterControl({ value, onChange }: { value: SourceFilter; onChange: (v: SourceFilter) => void }) {
  return (
    <div role="group" aria-label="Filter by source" className="flex w-full rounded-md border border-border-strong bg-surface p-0.5 sm:w-fit">
      {options.map((option) => (
        <button
          key={option.value}
          type="button"
          aria-pressed={value === option.value}
          onClick={() => onChange(option.value)}
          className={cn(
            'min-h-9 flex-1 rounded-sm px-1 text-xs leading-tight font-medium whitespace-nowrap sm:flex-none sm:px-4 sm:text-sm',
            value === option.value ? 'bg-primary text-primary-fg' : 'text-fg-muted hover:bg-tint hover:text-primary',
          )}
        >
          {option.label}
        </button>
      ))}
    </div>
  )
}
