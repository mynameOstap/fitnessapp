import { useState } from 'react'
import type { FormEvent } from 'react'
import { Link } from 'react-router'
import { api } from '../api/client'
import type { WorkoutDetails, WorkoutSession } from '../api/types'
import { formatNumber } from '../format'
import { useSubmit } from '../hooks/useSubmit'
import Status from './Status'

export default function SessionForm({ workout }: { workout: WorkoutDetails }) {
  const [saved, setSaved] = useState<WorkoutSession | null>(null)
  const { error, isSubmitting, submit } = useSubmit()

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const form = new FormData(event.currentTarget)
    const completedAt = String(form.get('completedAt'))
    const body = {
      workoutId: workout.id,
      durationMinutes: Number(form.get('durationMinutes')),
      exercisesCompleted: Number(form.get('exercisesCompleted')),
      completedAt: completedAt ? new Date(completedAt).toISOString() : null,
    }

    setSaved(null)
    void submit(async () => {
      setSaved(await api<WorkoutSession>('sessions', { method: 'POST', body }))
    })
  }

  return (
    <form className="card generator" onSubmit={handleSubmit}>
      <h2>Записати виконане тренування</h2>
      <div className="filters">
        <label>
          Хвилин
          <input
            name="durationMinutes"
            type="number"
            min={1}
            max={600}
            defaultValue={workout.durationMinutes}
            required
          />
        </label>
        <label>
          Виконано вправ
          <input
            name="exercisesCompleted"
            type="number"
            min={0}
            max={workout.exercises.length}
            defaultValue={workout.exercises.length}
            required
          />
        </label>
        <label>
          Коли (порожньо – зараз)
          <input name="completedAt" type="datetime-local" />
        </label>
        <button disabled={isSubmitting}>Записати</button>
      </div>
      <Status isLoading={false} error={error} />
      {saved && (
        <p className="success" role="status">
          Записано! Спалено {formatNumber(saved.caloriesBurned)} ккал.{' '}
          <Link to="/progress">Переглянути прогрес</Link>
        </p>
      )}
    </form>
  )
}
