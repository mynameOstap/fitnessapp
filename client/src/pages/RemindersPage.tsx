import type { FormEvent } from 'react'
import { useOutletContext } from 'react-router'
import { api } from '../api/client'
import type { Reminder, WorkoutSummary } from '../api/types'
import Options from '../components/Options'
import Status from '../components/Status'
import { formatDateTime } from '../format'
import { useApi } from '../hooks/useApi'
import type { NotificationsState } from '../hooks/useNotifications'
import { useSubmit } from '../hooks/useSubmit'
import { dayLabels } from '../labels'

export default function RemindersPage() {
  const notifications = useOutletContext<NotificationsState>()
  const reminders = useApi<Reminder[]>('reminders')
  const workouts = useApi<WorkoutSummary[]>('workouts')
  const { error, isSubmitting, submit } = useSubmit()

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const form = new FormData(event.currentTarget)
    const body = {
      message: form.get('message'),
      dayOfWeek: form.get('dayOfWeek'),
      time: form.get('time'),
      workoutId: form.get('workoutId') ? Number(form.get('workoutId')) : null,
      isEnabled: true,
    }

    void submit(async () => {
      await api<Reminder>('reminders', { method: 'POST', body })
      reminders.reload()
    })
  }

  function handleToggle(reminder: Reminder) {
    void submit(async () => {
      await api<Reminder>(`reminders/${reminder.id}`, {
        method: 'PUT',
        body: { ...reminder, isEnabled: !reminder.isEnabled },
      })
      reminders.reload()
    })
  }

  function handleDelete(reminder: Reminder) {
    if (!window.confirm(`Видалити нагадування «${reminder.message}»?`)) {
      return
    }

    void submit(async () => {
      await api<void>(`reminders/${reminder.id}`, { method: 'DELETE' })
      reminders.reload()
    })
  }

  function markAsRead(path: string) {
    void submit(async () => {
      await api<void>(path, { method: 'PUT' })
      notifications.reload()
    })
  }

  return (
    <section className="stack">
      <h1>Нагадування</h1>
      <Status isLoading={false} error={error} />
      <form className="card stack" onSubmit={handleSubmit}>
        <h2>Нове нагадування</h2>
        <div className="filters compact">
          <label>
            Текст
            <input
              name="message"
              defaultValue="Час на тренування"
              minLength={2}
              maxLength={200}
              required
            />
          </label>
          <label>
            Тренування
            <select name="workoutId">
              <option value="">Будь-яке</option>
              {workouts.data?.map((workout) => (
                <option key={workout.id} value={workout.id}>
                  {workout.title}
                </option>
              ))}
            </select>
          </label>
          <label>
            День
            <select name="dayOfWeek">
              <Options labels={dayLabels} />
            </select>
          </label>
          <label>
            Час
            <input name="time" type="time" defaultValue="18:00" required />
          </label>
          <button disabled={isSubmitting}>Додати</button>
        </div>
      </form>
      <div className="card stack">
        <h2>Мій розклад</h2>
        {!reminders.data && <Status isLoading={reminders.isLoading} error={reminders.error} />}
        {reminders.data?.length === 0 && <p className="muted">Нагадувань ще немає.</p>}
        <ul className="rows">
          {reminders.data?.map((reminder) => (
            <li key={reminder.id}>
              <span>
                {dayLabels[reminder.dayOfWeek]}, {reminder.time.slice(0, 5)}: {reminder.message}
                <small>
                  {reminder.workoutTitle ?? 'Будь-яке тренування'}
                  {!reminder.isEnabled && ' · вимкнено'}
                </small>
              </span>
              <span className="actions">
                <button
                  type="button"
                  className="link"
                  disabled={isSubmitting}
                  onClick={() => handleToggle(reminder)}
                >
                  {reminder.isEnabled ? 'Вимкнути' : 'Увімкнути'}
                </button>
                <button
                  type="button"
                  className="link danger"
                  disabled={isSubmitting}
                  onClick={() => handleDelete(reminder)}
                >
                  Видалити
                </button>
              </span>
            </li>
          ))}
        </ul>
      </div>
      <div className="card stack">
        <div className="title-row">
          <h2>Сповіщення</h2>
          {notifications.data !== null && notifications.data.unreadCount > 0 && (
            <button
              type="button"
              className="link"
              disabled={isSubmitting}
              onClick={() => markAsRead('notifications/read')}
            >
              Прочитати всі
            </button>
          )}
        </div>
        {!notifications.data && (
          <Status isLoading={notifications.isLoading} error={notifications.error} />
        )}
        {notifications.data?.items.length === 0 && <p className="muted">Сповіщень ще немає.</p>}
        <ul className="rows">
          {notifications.data?.items.map((item) => (
            <li key={item.id}>
              <span>
                {item.isRead ? item.title : <strong>{item.title}</strong>}
                <small>
                  {item.message} · {formatDateTime(item.createdAt)}
                </small>
              </span>
              {!item.isRead && (
                <button
                  type="button"
                  className="link"
                  disabled={isSubmitting}
                  onClick={() => markAsRead(`notifications/${item.id}/read`)}
                >
                  Прочитано
                </button>
              )}
            </li>
          ))}
        </ul>
      </div>
    </section>
  )
}
