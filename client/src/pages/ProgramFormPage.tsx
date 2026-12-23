import { useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useNavigate, useParams } from 'react-router'
import { api } from '../api/client'
import type { DayOfWeek, Program, WorkoutSummary } from '../api/types'
import Options from '../components/Options'
import Status from '../components/Status'
import { useApi } from '../hooks/useApi'
import { useSubmit } from '../hooks/useSubmit'
import { dayLabels, difficultyLabels, goalLabels } from '../labels'

interface ScheduleItem {
  key: number
  workoutId: number
  dayOfWeek: DayOfWeek
}

interface ProgramFormProps {
  program: Program | null
  workouts: WorkoutSummary[]
}

const maxItems = 21

export default function ProgramFormPage() {
  const { id } = useParams()

  return (
    <section className="medium">
      <Link to="/programs">← До програм</Link>
      <h1>{id ? 'Зміна програми' : 'Нова програма'}</h1>
      {id ? <EditProgram id={id} /> : <WorkoutLoader program={null} />}
    </section>
  )
}

function EditProgram({ id }: { id: string }) {
  const { data, error, isLoading } = useApi<Program>(`programs/${id}`)

  return data ? <WorkoutLoader program={data} /> : <Status isLoading={isLoading} error={error} />
}

function WorkoutLoader({ program }: { program: Program | null }) {
  const { data, error, isLoading } = useApi<WorkoutSummary[]>('workouts')

  return data ? (
    <ProgramForm program={program} workouts={data} />
  ) : (
    <Status isLoading={isLoading} error={error} />
  )
}

function ProgramForm({ program, workouts }: ProgramFormProps) {
  const navigate = useNavigate()
  const { error, isSubmitting, submit } = useSubmit()
  const [items, setItems] = useState<ScheduleItem[]>(() =>
    program
      ? program.workouts.map(({ workoutId, dayOfWeek }, key) => ({ key, workoutId, dayOfWeek }))
      : createItems(workouts),
  )

  function updateItem(key: number, changes: Partial<ScheduleItem>) {
    setItems((current) => current.map((item) => (item.key === key ? { ...item, ...changes } : item)))
  }

  function addItem() {
    setItems((current) => [
      ...current,
      {
        key: Math.max(-1, ...current.map((item) => item.key)) + 1,
        workoutId: workouts[0].id,
        dayOfWeek: findFreeDay(current),
      },
    ])
  }

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const form = new FormData(event.currentTarget)
    const body = {
      title: form.get('title'),
      goal: form.get('goal'),
      difficulty: form.get('difficulty'),
      durationWeeks: Number(form.get('durationWeeks')),
      workouts: items.map(({ workoutId, dayOfWeek }) => ({ workoutId, dayOfWeek })),
    }

    void submit(async () => {
      await api<Program>(program ? `programs/${program.id}` : 'programs', {
        method: program ? 'PUT' : 'POST',
        body,
      })
      await navigate('/programs')
    })
  }

  return (
    <form className="card form" onSubmit={handleSubmit}>
      <label>
        Назва
        <input name="title" defaultValue={program?.title} minLength={3} maxLength={100} required />
      </label>
      <div className="form-row">
        <label>
          Ціль
          <select name="goal" defaultValue={program?.goal}>
            <Options labels={goalLabels} />
          </select>
        </label>
        <label>
          Рівень
          <select name="difficulty" defaultValue={program?.difficulty}>
            <Options labels={difficultyLabels} />
          </select>
        </label>
        <label>
          Тижнів
          <input
            name="durationWeeks"
            type="number"
            min={1}
            max={52}
            defaultValue={program?.durationWeeks ?? 4}
            required
          />
        </label>
      </div>
      <fieldset>
        <legend>Розклад на тиждень</legend>
        {items.map((item, index) => (
          <div key={item.key} className="schedule-row">
            <select
              aria-label={`День тренування ${index + 1}`}
              value={item.dayOfWeek}
              onChange={(event) =>
                updateItem(item.key, { dayOfWeek: event.target.value as DayOfWeek })
              }
            >
              <Options labels={dayLabels} />
            </select>
            <select
              aria-label={`Тренування ${index + 1}`}
              value={item.workoutId}
              onChange={(event) => updateItem(item.key, { workoutId: Number(event.target.value) })}
            >
              {workouts.map((workout) => (
                <option key={workout.id} value={workout.id}>
                  {workout.title} ({workout.durationMinutes} хв)
                </option>
              ))}
            </select>
            <button
              type="button"
              className="link danger"
              aria-label={`Прибрати тренування ${index + 1}`}
              disabled={items.length === 1}
              onClick={() => setItems(items.filter(({ key }) => key !== item.key))}
            >
              Прибрати
            </button>
          </div>
        ))}
        <button
          type="button"
          className="secondary"
          disabled={items.length >= maxItems || workouts.length === 0}
          onClick={addItem}
        >
          Додати тренування
        </button>
      </fieldset>
      <Status isLoading={false} error={error} />
      <button disabled={isSubmitting || items.length === 0}>Зберегти програму</button>
    </form>
  )
}

function createItems(workouts: WorkoutSummary[]): ScheduleItem[] {
  return workouts.length > 0 ? [{ key: 0, workoutId: workouts[0].id, dayOfWeek: 'Monday' }] : []
}

function findFreeDay(items: ScheduleItem[]): DayOfWeek {
  const days = Object.keys(dayLabels) as DayOfWeek[]
  return days.find((day) => items.every((item) => item.dayOfWeek !== day)) ?? 'Monday'
}
