import { Link, useParams } from 'react-router'
import { useSession } from '../api/session'
import type { WorkoutDetails, WorkoutExercise } from '../api/types'
import SessionForm from '../components/SessionForm'
import Status from '../components/Status'
import { useApi } from '../hooks/useApi'
import { difficultyLabels, workoutTypeLabels } from '../labels'

export default function WorkoutDetailsPage() {
  const { id } = useParams()
  const session = useSession()
  const { data, error, isLoading } = useApi<WorkoutDetails>(`workouts/${id}`)

  return (
    <section>
      <Link to="/workouts">← До бібліотеки</Link>
      {data ? (
        <div className={`workout ${data.type.toLowerCase()}`}>
          <h1>{data.title}</h1>
          <span className="tag">{workoutTypeLabels[data.type]}</span>
          <p>{data.description}</p>
          <p className="meta">
            {data.durationMinutes} хв · рівень: {difficultyLabels[data.difficulty].toLowerCase()}
          </p>
          {session && <SessionForm key={data.id} workout={data} />}
          <ol className="exercises">
            {data.exercises.map((exercise) => (
              <li key={exercise.exerciseId} className="card">
                <div>
                  <h2>{exercise.name}</h2>
                  <p>{exercise.description}</p>
                  <p className="meta">{exercise.muscleGroup}</p>
                </div>
                <strong>{formatVolume(exercise)}</strong>
              </li>
            ))}
          </ol>
        </div>
      ) : (
        <Status isLoading={isLoading} error={error} />
      )}
    </section>
  )
}

function formatVolume({ sets, repetitions, durationSeconds }: WorkoutExercise) {
  return repetitions ? `${sets} × ${repetitions} разів` : `${sets} × ${durationSeconds} с`
}
