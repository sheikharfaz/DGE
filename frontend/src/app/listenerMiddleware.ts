import { createListenerMiddleware, isAnyOf } from '@reduxjs/toolkit'
import { sessionExpired, signedIn, signedOut, STORAGE_KEY } from '@/features/auth/authSlice'
import { baseApi } from '@/services/baseApi'

export function createAuthListener() {
  const listener = createListenerMiddleware()

  listener.startListening({
    actionCreator: signedIn,
    effect: (action) => sessionStorage.setItem(STORAGE_KEY, JSON.stringify(action.payload)),
  })

  listener.startListening({
    matcher: isAnyOf(signedOut, sessionExpired),
    effect: (_, api) => {
      sessionStorage.removeItem(STORAGE_KEY)
      // Drop cached data so the next user never sees the previous user's favourites.
      api.dispatch(baseApi.util.resetApiState())
    },
  })

  return listener.middleware
}
