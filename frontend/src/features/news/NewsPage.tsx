import { useSearchParams } from 'react-router-dom'
import { PageHeading } from '@/components/PageHeading'
import { CardSkeletons, EmptyState, ErrorState } from '@/components/states'
import { SaveButton } from '@/features/favorites/SaveButton'
import type { SourceFilter } from '@/services/types'
import { useGetNewsQuery } from './newsApi'
import { NewsGrid } from './NewsGrid'
import { Pager } from './Pager'
import { SearchBar } from './SearchBar'
import { SourceFilterControl } from './SourceFilterControl'
import { SourceNotice } from './SourceNotice'

/** With no search in the URL we show space news; an empty search shows the latest of everything. */
const DEFAULT_SEARCH = 'nasa'

export function NewsPage() {
  const [params, setParams] = useSearchParams()
  const search = params.get('q') ?? DEFAULT_SEARCH
  const page = Math.max(1, Math.trunc(Number(params.get('page'))) || 1)
  const rawSource = params.get('source')
  const source: SourceFilter = rawSource === 'spaceflight' || rawSource === 'hackernews' ? rawSource : 'all'

  const { currentData, isFetching, isError, refetch } = useGetNewsQuery({ search, page, source })

  /** The URL holds the view, so refresh and the back button work. */
  function show(next: { q?: string; page?: number; source?: SourceFilter }) {
    const merged = { q: search, page, source, ...next }
    setParams({
      q: merged.q,
      ...(merged.page > 1 ? { page: String(merged.page) } : {}),
      ...(merged.source === 'all' ? {} : { source: merged.source }),
    })
    window.scrollTo({ top: 0 })
  }

  let content
  if (!currentData && isFetching) {
    content = <CardSkeletons withLead={page === 1} />
  } else if (isError || !currentData) {
    content = (
      <ErrorState
        title="The news could not be loaded"
        message="The news sources did not respond. Try again in a moment."
        onRetry={refetch}
      />
    )
  } else {
    content = (
      <>
        <SourceNotice failedSources={currentData.failedSources} />
        {currentData.items.length === 0 ? (
          <EmptyState title="No results" message={`Nothing matched “${search}”. Try a different search.`} />
        ) : (
          <NewsGrid items={currentData.items} withLead={page === 1} renderAction={(item) => <SaveButton item={item} />} />
        )}
        {(page > 1 || currentData.items.length > 0) && (
          <Pager page={page} hasMore={currentData.hasMore} onChange={(p) => show({ page: p })} />
        )}
      </>
    )
  }

  return (
    <div className="flex flex-col gap-6">
      <PageHeading title={search ? `News about “${search}”` : 'Latest news'} />
      <div className="flex flex-col gap-3 lg:flex-row lg:items-center lg:justify-between">
        <SearchBar key={search} initial={search} onSearch={(q) => show({ q, page: 1 })} />
        <SourceFilterControl value={source} onChange={(s) => show({ source: s, page: 1 })} />
      </div>
      {content}
    </div>
  )
}
