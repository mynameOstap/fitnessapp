import { Suspense } from 'react'
import { Link, NavLink, Outlet } from 'react-router'
import { setSession, useSession } from '../api/session'
import { useNotifications } from '../hooks/useNotifications'

export default function Layout() {
  const session = useSession()

  return <Shell key={session?.userId ?? 'guest'} />
}

function Shell() {
  const session = useSession()
  const notifications = useNotifications()
  const unreadCount = notifications.data?.unreadCount ?? 0

  return (
    <>
      <header className="header">
        <div className="header-inner">
          <Link className="logo" to="/">
            Fitness<span>App</span>
          </Link>
          <nav>
            {session && <NavLink to="/progress">Прогрес</NavLink>}
            <NavLink to="/workouts">Тренування</NavLink>
            {session && (
              <>
                <NavLink to="/programs">Програми</NavLink>
                <NavLink to="/community">Спільнота</NavLink>
                <NavLink to="/reminders">
                  Нагадування
                  {unreadCount > 0 && (
                    <span className="badge" aria-label={`Непрочитаних: ${unreadCount}`}>
                      {unreadCount}
                    </span>
                  )}
                </NavLink>
              </>
            )}
            {session?.role === 'Admin' && <NavLink to="/admin">Адмін</NavLink>}
          </nav>
          <div className="account">
            {session ? (
              <>
                <NavLink to="/profile">{session.name}</NavLink>
                <button type="button" className="link" onClick={() => setSession(null)}>
                  Вийти
                </button>
              </>
            ) : (
              <>
                <NavLink to="/login">Увійти</NavLink>
                <NavLink to="/register">Реєстрація</NavLink>
              </>
            )}
          </div>
        </div>
      </header>
      <main>
        <Suspense fallback={<p className="muted">Завантаження...</p>}>
          <Outlet context={notifications} />
        </Suspense>
      </main>
    </>
  )
}
