import type { ReactNode } from 'react'
import { cn } from '@/lib/utils'
import type { NewsItem } from '@/services/types'
import { NewsCard } from './NewsCard'

interface Props {
  items: NewsItem[]
  withLead?: boolean
  renderAction: (item: NewsItem) => ReactNode
}

/** One column on phones, two on tablets, three on desktop. */
export function NewsGrid({ items, withLead = false, renderAction }: Props) {
  return (
    <ul className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3 lg:gap-6">
      {items.map((item, index) => {
        const lead = withLead && index === 0
        return (
          <li key={item.id} className={cn('min-w-0', lead && 'sm:col-span-2 lg:col-span-3')}>
            <NewsCard item={item} lead={lead} action={renderAction(item)} />
          </li>
        )
      })}
    </ul>
  )
}
