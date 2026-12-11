import type { ReactNode } from 'react'
import { formatDate } from '@/lib/format'
import { cn } from '@/lib/utils'
import type { NewsItem } from '@/services/types'
import { ArticleImage } from './ArticleImage'

interface Props {
  item: NewsItem
  /** The save or remove control. */
  action: ReactNode
  /** The first story on page one gets a wide, larger treatment. */
  lead?: boolean
}

export function NewsCard({ item, action, lead = false }: Props) {
  return (
    <article
      className={cn(
        'group relative flex h-full flex-col overflow-hidden rounded-card border border-border bg-surface hover:border-interactive',
        lead && 'lg:grid lg:grid-cols-5',
      )}
    >
      <ArticleImage item={item} className={cn('aspect-video w-full', lead && 'lg:col-span-3 lg:h-full')} />

      <div className={cn('flex flex-1 flex-col gap-2 p-4', lead && 'lg:col-span-2 lg:justify-center lg:gap-4 lg:p-8')}>
        <div className="flex flex-wrap items-center justify-between gap-x-3 gap-y-1 text-sm text-fg-muted">
          <span className="flex items-center gap-2 font-medium">
            <span
              aria-hidden
              className={cn('size-2.5', item.source === 'Hacker News' ? 'bg-source-hackernews' : 'bg-source-spaceflight')}
            />
            {item.source}
          </span>
          <time dateTime={item.publishedAt}>{formatDate(item.publishedAt)}</time>
        </div>

        <h2 className={cn('text-lg leading-snug font-semibold text-pretty', lead && 'sm:text-2xl lg:text-3xl lg:leading-tight')}>
          {/* The ::after overlay makes the whole card clickable while keeping one real link. */}
          <a
            href={item.url}
            target="_blank"
            rel="noopener noreferrer"
            className="after:absolute after:inset-0 group-hover:text-interactive"
          >
            {item.title}
          </a>
        </h2>

        {item.summary && (
          <p className={cn('line-clamp-3 text-base leading-relaxed text-fg-muted', lead && 'lg:text-lg')}>{item.summary}</p>
        )}

        <div className={cn('relative z-10 mt-auto flex justify-end pt-2', lead && 'lg:mt-0 lg:justify-start')}>{action}</div>
      </div>
    </article>
  )
}
