import { Navigate, Outlet, useLocation, useOutletContext } from 'react-router'
import { useSession } from '../api/session'
import type { UserRole } from '../api/types'

interface ProtectedRouteProps {
  role?: UserRole
}

export default function ProtectedRoute({ role }: ProtectedRouteProps) {
  const session = useSession()
  const context = useOutletContext()
  const location = useLocation()

  if (!session) {
    return <Navigate to="/login" replace state={{ from: location.pathname }} />
  }

  return role && session.role !== role ? <Navigate to="/" replace /> : <Outlet context={context} />
}
