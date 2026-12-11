/** Mirrors docs/API-SPEC.md. */
export interface NewsItem {
  id: string
  title: string
  summary: string | null
  imageUrl: string | null
  source: string
  publishedAt: string
  url: string
}

export interface NewsPage {
  items: NewsItem[]
  page: number
  pageSize: number
  hasMore: boolean
  failedSources: string[]
}

export type SourceFilter = 'all' | 'spaceflight' | 'hackernews'

export interface Favorite extends NewsItem {
  savedAt: string
}

export interface LoginRequest {
  username: string
  password: string
}

export interface LoginResponse {
  token: string
  expiresAt: string
  username: string
}
