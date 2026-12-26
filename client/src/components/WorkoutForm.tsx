import { useState } from 'react'
import type { FormEvent } from 'react'
import type { Exercise, WorkoutDetails } from '../api/types'
import { useApi } from '../hooks/useApi'
import { difficultyLabels, workoutTypeLabels } from '../labels'
import FormActions from './FormActions'
import Options from './Options'
import Status from './Status'

interface WorkoutFormProps {
  workoutId: number | null
  error: string | null
  isSubmitting: boolean
  onSave: (body: unknown) => void
  onCancel: () => void
}

interface FieldsProps extends Omit<WorkoutFormProps, 'workoutId'> {
  workout: WorkoutDetails | null
  exercises: Exercise[]
}

interface ExerciseItem {
  key: number
  exerciseId: number
  sets: number
  mode: 'repetitions' | 'durationSeconds'
  amount: number
}

const modeLabels = { repetitions: 'Повторення', durationSeconds: 'Секунди' }
const maxItems = 30

export default function WorkoutForm({ workoutId, ...props }: WorkoutFormProps) {
  const exercises = useApi<Exercise[]>('exercises')
  const workout = useApi<WorkoutDetails>(workoutId === null ? null : `workouts/${workoutId}`)

  if (!exercises.data || (workoutId !== null && !workout.data)) {
    return (
      <Status
        isLoading={exercises.isLoading || workout.isLoading}
        error={exercises.error ?? workout.error}
      />
    )
  }

  return <Fields {...props} workout={workout.data} exercises={exercises.data} />
}

function Fields({ workout, exercises, error, isSubmitting, onSave, onCancel }: FieldsProps) {
  const [items, setItems] = useState<ExerciseItem[]>(() => createItems(workout, exercises))
  const nextExercise = exercises.find(({ id }) => items.every((item) => item.exerciseId !== id))

  function updateItem(key: number, changes: Partial<ExerciseItem>) {
    setItems((current) => current.map((item) => (item.key === key ? { ...item, ...changes } : item)))
  }

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const form = Object.fromEntries(new FormData(event.currentTarget))
    onSave({
      title: form.title,
      description: form.description,
      type: form.type,
      difficulty: form.difficulty,
      durationMinutes: Number(form.durationMinutes),
      exercises: items.map(({ exerciseId, sets, mode, amount }) => ({
        exerciseId,
        sets,
        [mode]: amount,
      })),
    })
  }

  return (
    <form className="card form" onSubmit={handleSubmit}>
      <h2>{workout ? 'Зміна тренування' : 'Нове тренування'}</h2>
      <label>
        Назва
        <input name="title" defaultValue={workout?.title} minLength={3} maxLength={100} required />
      </label>
      <label>
        Опис
        <input name="description" defaultValue={workout?.description} maxLength={1000} required />
      </label>
      <div className="form-row">
        <label>
          Тип
          <select name="type" defaultValue={workout?.type}>
            <Options labels={workoutTypeLabels} />
          </select>
        </label>
        <label>
          Рівень
          <select name="difficulty" defaultValue={workout?.difficulty}>
            <Options labels={difficultyLabels} />
          </select>
        </label>
        <label>
          Хвилин
          <input
            name="durationMinutes"
            type="number"
            min={5}
            max={300}
            defaultValue={workout?.durationMinutes ?? 30}
            required
          />
        </label>
      </div>
      <fieldset>
        <legend>Вправи</legend>
        {items.map((item) => (
          <div key={item.key} className="exercise-row">
            <label>
              Вправа
              <select
                value={item.exerciseId}
                onChange={(event) =>
                  updateItem(item.key, { exerciseId: Number(event.target.value) })
                }
              >
                {exercises.map((exercise) => (
                  <option key={exercise.id} value={exercise.id}>
                    {exercise.name}
                  </option>
                ))}
              </select>
            </label>
            <label>
              Підходів
              <input
                type="number"
                min={1}
                max={20}
                value={item.sets || ''}
                onChange={(event) => updateItem(item.key, { sets: Number(event.target.value) })}
                required
              />
            </label>
            <label>
              Одиниця
              <select
                value={item.mode}
                onChange={(event) =>
                  updateItem(item.key, { mode: event.target.value as ExerciseItem['mode'] })
                }
              >
                <Options labels={modeLabels} />
              </select>
            </label>
            <label>
              Кількість
              <input
                type="number"
                min={item.mode === 'repetitions' ? 1 : 5}
                max={item.mode === 'repetitions' ? 1000 : 7200}
                value={item.amount || ''}
                onChange={(event) => updateItem(item.key, { amount: Number(event.target.value) })}
                required
              />
            </label>
            <button
              type="button"
              className="link danger"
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
          disabled={!nextExercise || items.length >= maxItems}
          onClick={() => nextExercise && setItems([...items, createItem(items, nextExercise.id)])}
        >
          Додати вправу
        </button>
      </fieldset>
      <Status isLoading={false} error={error} />
      <FormActions isEditing={workout !== null} isSubmitting={isSubmitting} onCancel={onCancel} />
    </form>
  )
}

function createItem(items: ExerciseItem[], exerciseId: number): ExerciseItem {
  const key = Math.max(-1, ...items.map((item) => item.key)) + 1
  return { key, exerciseId, sets: 3, mode: 'durationSeconds', amount: 45 }
}

function createItems(workout: WorkoutDetails | null, exercises: Exercise[]): ExerciseItem[] {
  if (!workout) {
    return exercises.length > 0 ? [createItem([], exercises[0].id)] : []
  }

  return workout.exercises.map((exercise, key) => ({
    key,
    exerciseId: exercise.exerciseId,
    sets: exercise.sets,
    mode: exercise.repetitions === null ? 'durationSeconds' : 'repetitions',
    amount: exercise.repetitions ?? exercise.durationSeconds ?? 0,
  }))
}
