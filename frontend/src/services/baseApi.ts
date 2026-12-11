import {
  createApi,
  fetchBaseQuery,
  type BaseQueryFn,
  type FetchArgs,
  type FetchBaseQueryError,
} from '@reduxjs/toolkit/query/react'
import { sessionExpired, type AuthState } from '@/features/auth/authSlice'

const rawBaseQuery = fetchBaseQuery({
  baseUrl: new URL('/api', window.location.origin).href,
  prepareHeaders: (headers, { getState }) => {
    const { session } = (getState() as { auth: AuthState }).auth
    if (session) headers.set('Authorization', `Bearer ${session.token}`)
    return headers
  },
})

/**
 * A 401 means "your session is over" only if we actually sent a token.
 * A 401 from the login form just means the password was wrong.
 */
const baseQuery: BaseQueryFn<string | FetchArgs, unknown, FetchBaseQueryError> = async (args, api, extra) => {
  const sentToken = (api.getState() as { auth: AuthState }).auth.session?.token
  const result = await rawBaseQuery(args, api, extra)
  const currentToken = (api.getState() as { auth: AuthState }).auth.session?.token

  // Ignore a late 401 that belongs to an older session.
  if (result.error?.status === 401 && sentToken && sentToken === currentToken) {
    api.dispatch(sessionExpired())
  }
  return result
}

export const baseApi = createApi({
  reducerPath: 'api',
  baseQuery,
  tagTypes: ['Favorites'],
  endpoints: () => ({}),
})
