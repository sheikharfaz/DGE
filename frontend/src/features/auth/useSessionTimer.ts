import { useEffect } from 'react'
import { useAppDispatch, useAppSelector } from '@/app/hooks'
import { sessionExpired } from './authSlice'

/** Ends the session the moment the token expires, even if the user is idle. */
export function useSessionTimer() {
  const dispatch = useAppDispatch()
  const expiresAt = useAppSelector((s) => s.auth.session?.expiresAt)

  useEffect(() => {
    if (!expiresAt) return
    const deadline = Date.parse(expiresAt)
    const timer = window.setTimeout(() => dispatch(sessionExpired()), Math.max(0, deadline - Date.now()))

    // Timers pause while a laptop sleeps, so check again when the tab comes back.
    const check = () => {
      if (Date.now() >= deadline) dispatch(sessionExpired())
    }
    document.addEventListener('visibilitychange', check)

    return () => {
      window.clearTimeout(timer)
      document.removeEventListener('visibilitychange', check)
    }
  }, [expiresAt, dispatch])
}
