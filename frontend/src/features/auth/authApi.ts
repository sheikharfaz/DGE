import { baseApi } from '@/services/baseApi'
import type { LoginRequest, LoginResponse } from '@/services/types'

export const authApi = baseApi.injectEndpoints({
  endpoints: (build) => ({
    login: build.mutation<LoginResponse, LoginRequest>({
      query: (body) => ({ url: 'auth/login', method: 'POST', body }),
    }),
  }),
})

export const { useLoginMutation } = authApi
