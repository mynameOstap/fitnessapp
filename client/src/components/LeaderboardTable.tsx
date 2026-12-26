import type { Leaderboard } from '../api/types'
import { formatNumber } from '../format'
import { useApi } from '../hooks/useApi'
import Status from './Status'

export default function LeaderboardTable({ path }: { path: string }) {
  const { data, error, isLoading } = useApi<Leaderboard>(path)

  if (!data) {
    return <Status isLoading={isLoading} error={error} />
  }

  if (data.top.length === 0) {
    return <p className="muted">Результатів ще немає.</p>
  }

  const isInTop = data.top.some((entry) => entry.isCurrentUser)
  const entries = data.currentUser && !isInTop ? [...data.top, data.currentUser] : data.top

  return (
    <div className="table-wrap">
      <table>
        <thead>
          <tr>
            <th>Місце</th>
            <th>Користувач</th>
            <th>Результат</th>
          </tr>
        </thead>
        <tbody>
          {entries.map((entry, index) => (
            <tr key={index} className={entry.isCurrentUser ? 'current' : undefined}>
              <td>{entry.rank}</td>
              <td>
                {entry.name}
                {entry.isCurrentUser && ' (ти)'}
              </td>
              <td>{formatNumber(entry.value)}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
