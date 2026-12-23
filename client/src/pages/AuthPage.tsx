import type { FormEvent } from 'react'
import { Link, Navigate, useLocation } from 'react-router'
import { api } from '../api/client'
import { setSession, useSession } from '../api/session'
import type { Session } from '../api/types'
import { useSubmit } from '../hooks/useSubmit'

interface AuthPageProps {
  mode: 'login' | 'register'
}

export default function AuthPage({ mode }: AuthPageProps) {
  const session = useSession()
  const location = useLocation()
  const { error, isSubmitting, submit } = useSubmit()
  const isRegister = mode === 'register'
  const target = (location.state as { from?: string } | null)?.from

  if (session) {
    return <Navigate to={target ?? (isRegister ? '/profile' : '/workouts')} replace />
  }

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const body = Object.fromEntries(new FormData(event.currentTarget))

    void submit(async () => {
      setSession(await api<Session>(`auth/${mode}`, { method: 'POST', body }))
    })
  }

  return (
    <section className="narrow">
      <h1>{isRegister ? 'Створи акаунт' : 'З поверненням'}</h1>
      <form className="card form" onSubmit={handleSubmit}>
        {isRegister && (
          <label>
            Ім’я
            <input name="name" autoComplete="name" minLength={2} maxLength={100} required />
          </label>
        )}
        <label>
          Email
          <input name="email" type="email" autoComplete="email" maxLength={254} required />
        </label>
        <label>
          Пароль
          <input
            name="password"
            type="password"
            autoComplete={isRegister ? 'new-password' : 'current-password'}
            minLength={isRegister ? 8 : undefined}
            maxLength={100}
            required
          />
          {isRegister && <small>Щонайменше 8 символів</small>}
        </label>
        {error && (
          <p className="alert" role="alert">
            {error}
          </p>
        )}
        <button disabled={isSubmitting}>{isRegister ? 'Зареєструватися' : 'Увійти'}</button>
      </form>
      <p className="muted">
        {isRegister ? 'Уже маєш акаунт? ' : 'Ще немає акаунта? '}
        <Link to={isRegister ? '/login' : '/register'} state={location.state}>
          {isRegister ? 'Увійти' : 'Зареєструватися'}
        </Link>
      </p>
    </section>
  )
}
