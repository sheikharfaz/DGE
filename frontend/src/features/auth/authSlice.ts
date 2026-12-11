import { createSlice, type PayloadAction } from '@reduxjs/toolkit'
import type { LoginResponse } from '@/services/types'

export interface AuthState {
  session: LoginResponse | null
  /** True after a session ran out, so the login page can say why. */
  expired: boolean
}

export const STORAGE_KEY = 'dge-news.session'

/** Restores the session after a page refresh (ADR-0011). */
export function loadAuthState(now = Date.now()): AuthState {
  try {
    const raw = sessionStorage.getItem(STORAGE_KEY)
    if (raw) {
      const session = JSON.parse(raw) as LoginResponse
      if (Date.parse(session.expiresAt) > now) return { session, expired: false }
      sessionStorage.removeItem(STORAGE_KEY)
      return { session: null, expired: true }
    }
  } catch {
    // Unreadable storage just means "signed out".
  }
  return { session: null, expired: false }
}

const authSlice = createSlice({
  name: 'auth',
  initialState: () => loadAuthState(),
  reducers: {
    signedIn: (_, action: PayloadAction<LoginResponse>) => ({ session: action.payload, expired: false }),
    signedOut: () => ({ session: null, expired: false }),
    sessionExpired: () => ({ session: null, expired: true }),
  },
})

export const { signedIn, signedOut, sessionExpired } = authSlice.actions
export const authReducer = authSlice.reducer
