import { baseApi } from '@/services/baseApi'
import type { Favorite, NewsItem } from '@/services/types'

export const favoritesApi = baseApi.injectEndpoints({
  endpoints: (build) => ({
    getFavorites: build.query<Favorite[], void>({
      query: () => 'favorites',
      providesTags: ['Favorites'],
    }),
    addFavorite: build.mutation<Favorite, NewsItem>({
      query: (body) => ({ url: 'favorites', method: 'POST', body }),
      invalidatesTags: ['Favorites'],
    }),
    removeFavorite: build.mutation<void, string>({
      query: (id) => ({ url: `favorites/${encodeURIComponent(id)}`, method: 'DELETE' }),
      invalidatesTags: ['Favorites'],
    }),
  }),
})

export const { useGetFavoritesQuery, useAddFavoriteMutation, useRemoveFavoriteMutation } = favoritesApi
