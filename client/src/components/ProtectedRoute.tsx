import { Navigate, Outlet, useLocation } from 'react-router'
import { useSession } from '../api/session'

export default function ProtectedRoute() {
  const session = useSession()
  const location = useLocation()

  return session ? <Outlet /> : <Navigate to="/login" replace state={{ from: location.pathname }} />
}
