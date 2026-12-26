import { Link } from 'react-router'
import type { PopularWorkoutRow, Report } from '../api/types'
import { formatNumber, getPeriodStart } from '../format'
import { useApi } from '../hooks/useApi'
import { workoutTypeLabels } from '../labels'
import Status from './Status'

export default function PopularWorkouts({ days }: { days: number }) {
  const { data, error, isLoading } = useApi<Report<PopularWorkoutRow>>(
    `reports/popular-workouts?from=${getPeriodStart(days)}`,
  )

  if (!data) {
    return <Status isLoading={isLoading} error={error} />
  }

  if (data.rows.length === 0) {
    return <p className="muted">За цей період тренувань ще не було.</p>
  }

  return (
    <div className="table-wrap">
      <table>
        <thead>
          <tr>
            <th>№</th>
            <th>Тренування</th>
            <th>Тип</th>
            <th>Виконань</th>
            <th>Користувачів</th>
            <th>Середня тривалість</th>
          </tr>
        </thead>
        <tbody>
          {data.rows.map((row) => (
            <tr key={row.workoutId}>
              <td>{row.rank}</td>
              <td>
                <Link to={`/workouts/${row.workoutId}`}>{row.title}</Link>
              </td>
              <td>{workoutTypeLabels[row.type]}</td>
              <td>{row.sessions}</td>
              <td>{row.uniqueUsers}</td>
              <td>{formatNumber(row.averageMinutes)} хв</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
