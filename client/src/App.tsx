import { lazy } from 'react'
import { BrowserRouter, Navigate, Route, Routes } from 'react-router'
import { useSession } from './api/session'
import Layout from './components/Layout'
import ProtectedRoute from './components/ProtectedRoute'
import AuthPage from './pages/AuthPage'
import CommunityPage from './pages/CommunityPage'
import ProfilePage from './pages/ProfilePage'
import ProgramFormPage from './pages/ProgramFormPage'
import ProgramsPage from './pages/ProgramsPage'
import RemindersPage from './pages/RemindersPage'
import WorkoutDetailsPage from './pages/WorkoutDetailsPage'
import WorkoutsPage from './pages/WorkoutsPage'
import AdminChallengesPage from './pages/admin/AdminChallengesPage'
import AdminExercisesPage from './pages/admin/AdminExercisesPage'
import AdminLayout from './pages/admin/AdminLayout'
import AdminUsersPage from './pages/admin/AdminUsersPage'
import AdminWorkoutsPage from './pages/admin/AdminWorkoutsPage'

const ProgressPage = lazy(() => import('./pages/ProgressPage'))
const AdminReportsPage = lazy(() => import('./pages/admin/AdminReportsPage'))

export default function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route element={<Layout />}>
          <Route index element={<HomeRedirect />} />
          <Route path="login" element={<AuthPage key="login" mode="login" />} />
          <Route path="register" element={<AuthPage key="register" mode="register" />} />
          <Route path="workouts" element={<WorkoutsPage />} />
          <Route path="workouts/:id" element={<WorkoutDetailsPage />} />
          <Route element={<ProtectedRoute />}>
            <Route path="progress" element={<ProgressPage />} />
            <Route path="profile" element={<ProfilePage />} />
            <Route path="programs" element={<ProgramsPage />} />
            <Route path="programs/new" element={<ProgramFormPage key="new" />} />
            <Route path="programs/:id/edit" element={<ProgramFormPage key="edit" />} />
            <Route path="community" element={<CommunityPage />} />
            <Route path="reminders" element={<RemindersPage />} />
          </Route>
          <Route path="admin" element={<ProtectedRoute role="Admin" />}>
            <Route element={<AdminLayout />}>
              <Route index element={<Navigate to="workouts" replace />} />
              <Route path="workouts" element={<AdminWorkoutsPage />} />
              <Route path="exercises" element={<AdminExercisesPage />} />
              <Route path="challenges" element={<AdminChallengesPage />} />
              <Route path="users" element={<AdminUsersPage />} />
              <Route path="reports" element={<AdminReportsPage />} />
            </Route>
          </Route>
          <Route path="*" element={<h1>Сторінку не знайдено</h1>} />
        </Route>
      </Routes>
    </BrowserRouter>
  )
}

function HomeRedirect() {
  return <Navigate to={useSession() ? '/progress' : '/workouts'} replace />
}
