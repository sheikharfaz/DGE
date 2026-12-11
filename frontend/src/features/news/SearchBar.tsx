import { Search } from 'lucide-react'
import { useState, type FormEvent } from 'react'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'

export function SearchBar({ initial, onSearch }: { initial: string; onSearch: (term: string) => void }) {
  const [term, setTerm] = useState(initial)

  function submit(event: FormEvent) {
    event.preventDefault()
    onSearch(term.trim())
  }

  return (
    <form role="search" onSubmit={submit} className="flex w-full gap-2 lg:max-w-md">
      <label htmlFor="search" className="sr-only">
        Search news
      </label>
      <Input
        id="search"
        type="search"
        className="h-10 bg-surface"
        placeholder="Search news"
        maxLength={100}
        value={term}
        onChange={(e) => setTerm(e.target.value)}
      />
      <Button type="submit" size="lg">
        <Search aria-hidden />
        Search
      </Button>
    </form>
  )
}
