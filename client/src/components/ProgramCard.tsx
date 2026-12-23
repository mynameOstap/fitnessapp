import { Link } from 'react-router'
import type { DayOfWeek, Program } from '../api/types'
import { dayLabels, difficultyLabels, goalLabels } from '../labels'

interface ProgramCardProps {
  program: Program
  isDeleting: boolean
  onDelete: () => void
}

const days = Object.keys(dayLabels) as DayOfWeek[]

export default function ProgramCard({ program, isDeleting, onDelete }: ProgramCardProps) {
  return (
    <article className="card program">
      <div className="title-row">
        <div>
          <h2>{program.title}</h2>
          <p className="meta">
            {goalLabels[program.goal]} · рівень: {difficultyLabels[program.difficulty].toLowerCase()} ·
            тижнів: {program.durationWeeks} · {program.weeklyMinutes} хв на тиждень
          </p>
        </div>
        <div className="actions">
          <Link to={`/programs/${program.id}/edit`}>Змінити</Link>
          <button type="button" className="link danger" disabled={isDeleting} onClick={onDelete}>
            Видалити
          </button>
        </div>
      </div>
      <ol className="week">
        {days.map((day) => {
          const workouts = program.workouts.filter((workout) => workout.dayOfWeek === day)

          return (
            <li key={day} className={workouts.length === 0 ? 'rest' : undefined}>
              <span className="day">{dayLabels[day]}</span>
              {workouts.length === 0 && <span className="muted">Відпочинок</span>}
              {workouts.map((workout) => (
                <Link
                  key={workout.workoutId}
                  to={`/workouts/${workout.workoutId}`}
                  className={`slot ${workout.type.toLowerCase()}`}
                >
                  {workout.title}
                  <small>{workout.durationMinutes} хв</small>
                </Link>
              ))}
            </li>
          )
        })}
      </ol>
    </article>
  )
}
