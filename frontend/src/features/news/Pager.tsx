import { ChevronLeft, ChevronRight } from 'lucide-react'
import { Button } from '@/components/ui/button'

interface Props {
  page: number
  hasMore: boolean
  onChange: (page: number) => void
}

export function Pager({ page, hasMore, onChange }: Props) {
  return (
    <nav aria-label="Pages" className="flex items-center justify-between gap-4 border-t border-border pt-6">
      <Button variant="outline" size="lg" className="bg-surface" disabled={page <= 1} onClick={() => onChange(page - 1)}>
        <ChevronLeft aria-hidden />
        Previous
      </Button>
      <span className="text-sm text-fg-muted" aria-current="page">
        Page {page}
      </span>
      <Button variant="outline" size="lg" className="bg-surface" disabled={!hasMore} onClick={() => onChange(page + 1)}>
        Next
        <ChevronRight aria-hidden />
      </Button>
    </nav>
  )
}
