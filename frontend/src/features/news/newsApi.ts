import { baseApi } from '@/services/baseApi'
import type { NewsPage, SourceFilter } from '@/services/types'

export const PAGE_SIZE = 10

export interface NewsArgs {
  search: string
  page: number
  source: SourceFilter
}

export const newsApi = baseApi.injectEndpoints({
  endpoints: (build) => ({
    getNews: build.query<NewsPage, NewsArgs>({
      query: ({ search, page, source }) => ({
        url: 'news',
        params: { search, page, pageSize: PAGE_SIZE, ...(source === 'all' ? {} : { source }) },
      }),
    }),
  }),
})

export const { useGetNewsQuery } = newsApi
