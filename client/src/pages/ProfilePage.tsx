import { useState } from 'react'
import type { FormEvent } from 'react'
import { api } from '../api/client'
import { getSession, setSession } from '../api/session'
import type { Profile } from '../api/types'
import Options from '../components/Options'
import Status from '../components/Status'
import { useApi } from '../hooks/useApi'
import { useSubmit } from '../hooks/useSubmit'
import { genderLabels } from '../labels'

export default function ProfilePage() {
  const { data, error, isLoading } = useApi<Profile>('profile')

  return (
    <section className="narrow">
      <h1>Профіль</h1>
      {data ? <ProfileForm initial={data} /> : <Status isLoading={isLoading} error={error} />}
    </section>
  )
}

function ProfileForm({ initial }: { initial: Profile }) {
  const [profile, setProfile] = useState(initial)
  const [isSaved, setIsSaved] = useState(false)
  const { error, isSubmitting, submit } = useSubmit()

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const form = new FormData(event.currentTarget)
    const text = (name: string) => String(form.get(name)) || null
    const number = (name: string) => (form.get(name) ? Number(form.get(name)) : null)
    const body = {
      name: text('name'),
      gender: text('gender'),
      birthDate: text('birthDate'),
      weightKg: number('weightKg'),
      heightCm: number('heightCm'),
    }

    setIsSaved(false)
    void submit(async () => {
      const updated = await api<Profile>('profile', { method: 'PUT', body })
      const session = getSession()
      setProfile(updated)
      setIsSaved(true)

      if (session) {
        setSession({ ...session, name: updated.name })
      }
    })
  }

  return (
    <form className="card form" onSubmit={handleSubmit} onChange={() => setIsSaved(false)}>
      <p className="muted">
        {profile.email}
        {profile.age !== null && ` · вік: ${profile.age}`}
      </p>
      <label>
        Ім’я
        <input name="name" defaultValue={profile.name} minLength={2} maxLength={100} required />
      </label>
      <div className="form-row">
        <label>
          Стать
          <select name="gender" defaultValue={profile.gender ?? ''}>
            <option value="">Не вказано</option>
            <Options labels={genderLabels} />
          </select>
        </label>
        <label>
          Дата народження
          <input name="birthDate" type="date" defaultValue={profile.birthDate ?? ''} />
        </label>
      </div>
      <div className="form-row">
        <label>
          Вага, кг
          <input
            name="weightKg"
            type="number"
            min={20}
            max={400}
            step={0.1}
            defaultValue={profile.weightKg ?? ''}
          />
        </label>
        <label>
          Зріст, см
          <input
            name="heightCm"
            type="number"
            min={80}
            max={260}
            step={0.1}
            defaultValue={profile.heightCm ?? ''}
          />
        </label>
      </div>
      <small>За цими даними рахуються калорії. Зміна ваги потрапляє в історію прогресу.</small>
      {error && (
        <p className="alert" role="alert">
          {error}
        </p>
      )}
      {isSaved && (
        <p className="success" role="status">
          Зміни збережено
        </p>
      )}
      <button disabled={isSubmitting}>Зберегти</button>
    </form>
  )
}
