import { Link } from 'react-router-dom'
import { PageHeading } from '@/components/PageHeading'
import { CardSkeletons, EmptyState, ErrorState } from '@/components/states'
import { Button } from '@/components/ui/button'
import { NewsGrid } from '@/features/news/NewsGrid'
import { useGetFavoritesQuery } from './favoritesApi'
import { RemoveButton } from './RemoveButton'

export function FavoritesPage() {
  const { data, isLoading, isError, refetch } = useGetFavoritesQuery()

  let content
  if (isLoading) {
    content = <CardSkeletons />
  } else if (isError || !data) {
    content = <ErrorState title="Your favourites could not be loaded" message="Try again in a moment." onRetry={refetch} />
  } else if (data.length === 0) {
    content = (
      <EmptyState title="You have no favourites yet" message="Select Save on any article to keep it here.">
        <Button asChild>
          <Link to="/">Browse the news</Link>
        </Button>
      </EmptyState>
    )
  } else {
    content = <NewsGrid items={data} renderAction={(item) => <RemoveButton item={item} />} />
  }

  return (
    <div className="flex flex-col gap-6">
      <PageHeading title="My favourites" />
      {content}
    </div>
  )
}
