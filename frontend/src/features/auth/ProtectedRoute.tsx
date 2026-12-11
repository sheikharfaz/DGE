import { Navigate, Outlet } from 'react-router-dom'
import { useAppSelector } from '@/app/hooks'
import { useSessionTimer } from './useSessionTimer'

export function ProtectedRoute() {
  const signedIn = useAppSelector((s) => s.auth.session !== null)
  useSessionTimer()
  return signedIn ? <Outlet /> : <Navigate to="/login" replace />
}
