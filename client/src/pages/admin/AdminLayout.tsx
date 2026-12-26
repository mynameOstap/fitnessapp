import { NavLink, Outlet } from 'react-router'

export default function AdminLayout() {
  return (
    <section className="stack">
      <h1>Адмін-панель</h1>
      <nav className="tabs">
        <NavLink to="/admin/workouts">Тренування</NavLink>
        <NavLink to="/admin/exercises">Вправи</NavLink>
        <NavLink to="/admin/challenges">Челенджі</NavLink>
        <NavLink to="/admin/users">Користувачі</NavLink>
        <NavLink to="/admin/reports">Звіти</NavLink>
      </nav>
      <Outlet />
    </section>
  )
}
