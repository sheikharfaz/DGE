import { TriangleAlert } from 'lucide-react'
import { Alert, AlertDescription } from '@/components/ui/alert'

export function SourceNotice({ failedSources }: { failedSources: string[] }) {
  if (failedSources.length === 0) return null
  const names = failedSources.join(' and ')
  return (
    <Alert role="status" className="border-warning bg-warning-tint">
      <TriangleAlert aria-hidden />
      <AlertDescription className="text-fg">
        {names} is unavailable right now, showing results from other sources.
      </AlertDescription>
    </Alert>
  )
}
