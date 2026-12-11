import { Trash2 } from 'lucide-react'
import { toast } from 'sonner'
import { Button } from '@/components/ui/button'
import type { NewsItem } from '@/services/types'
import { useRemoveFavoriteMutation } from './favoritesApi'

export function RemoveButton({ item }: { item: NewsItem }) {
  const [remove, { isLoading }] = useRemoveFavoriteMutation()

  async function onClick() {
    const result = await remove(item.id)
    if (result.error) toast.error('Could not remove the article. Try again.')
  }

  return (
    <Button type="button" size="sm" variant="outline" aria-label={`Remove: ${item.title}`} disabled={isLoading} onClick={onClick}>
      <Trash2 aria-hidden />
      Remove
    </Button>
  )
}
