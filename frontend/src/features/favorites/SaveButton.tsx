import { Bookmark, BookmarkCheck } from 'lucide-react'
import { toast } from 'sonner'
import { Button } from '@/components/ui/button'
import type { NewsItem } from '@/services/types'
import { useAddFavoriteMutation, useGetFavoritesQuery, useRemoveFavoriteMutation } from './favoritesApi'

export function SaveButton({ item, className }: { item: NewsItem; className?: string }) {
  const { saved } = useGetFavoritesQuery(undefined, {
    selectFromResult: ({ data }) => ({ saved: data?.some((f) => f.id === item.id) ?? false }),
  })
  const [add, adding] = useAddFavoriteMutation()
  const [remove, removing] = useRemoveFavoriteMutation()

  async function toggle() {
    const { id, title, summary, imageUrl, source, publishedAt, url } = item
    const result = saved ? await remove(id) : await add({ id, title, summary, imageUrl, source, publishedAt, url })
    if (result.error) toast.error(saved ? 'Could not remove the article. Try again.' : 'Could not save the article. Try again.')
  }

  const Icon = saved ? BookmarkCheck : Bookmark

  return (
    <Button
      type="button"
      size="sm"
      variant={saved ? 'secondary' : 'outline'}
      aria-pressed={saved}
      aria-label={`${saved ? 'Saved' : 'Save'}: ${item.title}`}
      disabled={adding.isLoading || removing.isLoading}
      onClick={toggle}
      className={className}
    >
      <Icon aria-hidden />
      {saved ? 'Saved' : 'Save'}
    </Button>
  )
}
