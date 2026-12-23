import { BrowserRouter, Navigate, Route, Routes } from 'react-router'
import Layout from './components/Layout'
import ProtectedRoute from './components/ProtectedRoute'
import AuthPage from './pages/AuthPage'
import ProfilePage from './pages/ProfilePage'
import ProgramFormPage from './pages/ProgramFormPage'
import ProgramsPage from './pages/ProgramsPage'
import WorkoutDetailsPage from './pages/WorkoutDetailsPage'
import WorkoutsPage from './pages/WorkoutsPage'

export default function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route element={<Layout />}>
          <Route index element={<Navigate to="/workouts" replace />} />
          <Route path="login" element={<AuthPage key="login" mode="login" />} />
          <Route path="register" element={<AuthPage key="register" mode="register" />} />
          <Route path="workouts" element={<WorkoutsPage />} />
          <Route path="workouts/:id" element={<WorkoutDetailsPage />} />
          <Route element={<ProtectedRoute />}>
            <Route path="profile" element={<ProfilePage />} />
            <Route path="programs" element={<ProgramsPage />} />
            <Route path="programs/new" element={<ProgramFormPage key="new" />} />
            <Route path="programs/:id/edit" element={<ProgramFormPage key="edit" />} />
          </Route>
          <Route path="*" element={<h1>Сторінку не знайдено</h1>} />
        </Route>
      </Routes>
    </BrowserRouter>
  )
}
