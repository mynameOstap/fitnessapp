import type { UserSummary } from '../../api/types'
import Status from '../../components/Status'
import { formatDateTime } from '../../format'
import { useApi } from '../../hooks/useApi'

export default function AdminUsersPage() {
  const { data, error, isLoading } = useApi<UserSummary[]>('users')

  if (!data) {
    return <Status isLoading={isLoading} error={error} />
  }

  return (
    <div className="table-wrap">
      <table>
        <thead>
          <tr>
            <th>Ім’я</th>
            <th>Email</th>
            <th>Роль</th>
            <th>Зареєстровано</th>
          </tr>
        </thead>
        <tbody>
          {data.map((user) => (
            <tr key={user.id}>
              <td>{user.name}</td>
              <td>{user.email}</td>
              <td>{user.role === 'Admin' ? 'Адмін' : 'Користувач'}</td>
              <td>{formatDateTime(user.createdAt)}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}
