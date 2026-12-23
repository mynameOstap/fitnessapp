import { Link, NavLink, Outlet } from 'react-router'
import { setSession, useSession } from '../api/session'

export default function Layout() {
  const session = useSession()

  return (
    <>
      <header className="header">
        <div className="header-inner">
          <Link className="logo" to="/">
            Fitness<span>App</span>
          </Link>
          <nav>
            <NavLink to="/workouts">Тренування</NavLink>
            {session && <NavLink to="/programs">Програми</NavLink>}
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
        <Outlet />
      </main>
    </>
  )
}
