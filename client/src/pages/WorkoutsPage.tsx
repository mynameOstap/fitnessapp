import { Link, useSearchParams } from 'react-router'
import type { WorkoutSummary } from '../api/types'
import Options from '../components/Options'
import Status from '../components/Status'
import { useApi } from '../hooks/useApi'
import { difficultyLabels, workoutTypeLabels } from '../labels'

const durations = [20, 30, 45, 60]

export default function WorkoutsPage() {
  const [filters, setFilters] = useSearchParams()
  const { data, error, isLoading } = useApi<WorkoutSummary[]>(`workouts?${filters}`)

  function setFilter(name: string, value: string) {
    setFilters(
      (current) => {
        const next = new URLSearchParams(current)

        if (value) {
          next.set(name, value)
        } else {
          next.delete(name)
        }

        return next
      },
      { replace: true },
    )
  }

  return (
    <section>
      <h1>Бібліотека тренувань</h1>
      <div className="filters">
        <label className="grow">
          Пошук
          <input
            type="search"
            maxLength={100}
            placeholder="Наприклад, ранкова"
            value={filters.get('search') ?? ''}
            onChange={(event) => setFilter('search', event.target.value)}
          />
        </label>
        <label>
          Тип
          <select
            value={filters.get('type') ?? ''}
            onChange={(event) => setFilter('type', event.target.value)}
          >
            <option value="">Усі</option>
            <Options labels={workoutTypeLabels} />
          </select>
        </label>
        <label>
          Рівень
          <select
            value={filters.get('difficulty') ?? ''}
            onChange={(event) => setFilter('difficulty', event.target.value)}
          >
            <option value="">Усі</option>
            <Options labels={difficultyLabels} />
          </select>
        </label>
        <label>
          Тривалість
          <select
            value={filters.get('maxDuration') ?? ''}
            onChange={(event) => setFilter('maxDuration', event.target.value)}
          >
            <option value="">Будь-яка</option>
            {durations.map((minutes) => (
              <option key={minutes} value={minutes}>
                до {minutes} хв
              </option>
            ))}
          </select>
        </label>
      </div>
      {!data && <Status isLoading={isLoading} error={error} />}
      {data?.length === 0 && <p className="muted">За цими фільтрами тренувань немає.</p>}
      <div className="grid">
        {data?.map((workout) => (
          <Link
            key={workout.id}
            to={`/workouts/${workout.id}`}
            className={`card workout ${workout.type.toLowerCase()}`}
          >
            <span className="tag">{workoutTypeLabels[workout.type]}</span>
            <h2>{workout.title}</h2>
            <p>{workout.description}</p>
            <p className="meta">
              {workout.durationMinutes} хв · вправ: {workout.exerciseCount} · рівень:{' '}
              {difficultyLabels[workout.difficulty].toLowerCase()}
            </p>
          </Link>
        ))}
      </div>
    </section>
  )
}
