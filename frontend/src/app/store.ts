import { combineReducers, configureStore } from '@reduxjs/toolkit'
import { authReducer } from '@/features/auth/authSlice'
import { baseApi } from '@/services/baseApi'
import { createAuthListener } from './listenerMiddleware'

const rootReducer = combineReducers({
  auth: authReducer,
  [baseApi.reducerPath]: baseApi.reducer,
})

export function createStore() {
  return configureStore({
    reducer: rootReducer,
    middleware: (getDefault) => getDefault().prepend(createAuthListener()).concat(baseApi.middleware),
  })
}

export const store = createStore()

export type RootState = ReturnType<typeof rootReducer>
export type AppDispatch = typeof store.dispatch
