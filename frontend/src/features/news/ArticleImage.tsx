import { useState } from 'react'
import { domainOf } from '@/lib/format'
import { cn } from '@/lib/utils'
import type { NewsItem } from '@/services/types'

/** The article image, or a placeholder that names the publisher when there is none. */
export function ArticleImage({ item, className }: { item: NewsItem; className?: string }) {
  const [brokenUrl, setBrokenUrl] = useState<string | null>(null)

  if (!item.imageUrl || brokenUrl === item.imageUrl) {
    return (
      <div data-testid="image-placeholder" aria-hidden className={cn('flex flex-col justify-end gap-3 bg-tint p-4', className)}>
        <span className="h-1 w-8 bg-primary" />
        <span className="text-xl leading-tight font-medium break-all text-primary">{domainOf(item.url)}</span>
      </div>
    )
  }

  return (
    <img
      src={item.imageUrl}
      alt=""
      loading="lazy"
      referrerPolicy="no-referrer"
      onError={() => setBrokenUrl(item.imageUrl)}
      className={cn('bg-muted object-cover', className)}
    />
  )
}
