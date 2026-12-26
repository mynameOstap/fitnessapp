import { useState } from 'react'
import type { FormEvent } from 'react'
import { Link } from 'react-router'
import { api } from '../api/client'
import type { ProgressRow, Report, Statistics, WeightEntry, WorkoutSession } from '../api/types'
import PeriodSelect from '../components/PeriodSelect'
import StatTiles from '../components/StatTiles'
import Status from '../components/Status'
import TrendChart from '../components/TrendChart'
import { formatDate, formatDateTime, formatNumber, getPeriodStart, today } from '../format'
import { useApi } from '../hooks/useApi'
import { useSubmit } from '../hooks/useSubmit'

const metrics = {
  minutes: { label: 'Хвилини', unit: 'хв' },
  calories: { label: 'Калорії', unit: 'ккал' },
  workouts: { label: 'Тренування', unit: 'трен.' },
}

type ProgressMetric = keyof typeof metrics

export default function ProgressPage() {
  const [days, setDays] = useState(30)
  const [metric, setMetric] = useState<ProgressMetric>('minutes')
  const period = `from=${getPeriodStart(days)}&to=${today()}`
  const report = useApi<Report<ProgressRow>>(`reports/progress?${period}`)
  const statistics = useApi<Statistics>(`statistics?${period}`)
  const sessions = useApi<WorkoutSession[]>(`sessions?${period}`)
  const weights = useApi<WeightEntry[]>(`weight?${period}`)
  const change = useSubmit()

  function save(action: () => Promise<unknown>) {
    void change.submit(async () => {
      await action()
      report.reload()
      statistics.reload()
      sessions.reload()
      weights.reload()
    })
  }

  function handleWeightSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const form = new FormData(event.currentTarget)
    const body = { date: form.get('date'), weightKg: Number(form.get('weightKg')) }
    save(() => api<WeightEntry>('weight', { method: 'PUT', body }))
  }

  function handleDelete(path: string, question: string) {
    if (window.confirm(question)) {
      save(() => api<void>(path, { method: 'DELETE' }))
    }
  }

  return (
    <section className="stack">
      <div className="title-row">
        <h1>Мій прогрес</h1>
        <PeriodSelect days={days} onChange={setDays} />
      </div>
      <Status isLoading={false} error={change.error} />
      {statistics.data ? (
        <StatTiles
          items={[
            { label: 'Тренувань', value: statistics.data.totalWorkouts },
            { label: 'Хвилин', value: statistics.data.totalMinutes },
            { label: 'Виконано вправ', value: statistics.data.totalExercises },
            { label: 'Спалено ккал', value: statistics.data.totalCalories },
            { label: 'Зміна ваги, кг', value: statistics.data.weightChangeKg },
          ]}
        />
      ) : (
        <Status isLoading={statistics.isLoading} error={statistics.error} />
      )}
      <div className="card stack">
        <div className="title-row">
          <h2>Активність по днях</h2>
          <label className="inline">
            Показник
            <select
              value={metric}
              onChange={(event) => setMetric(event.target.value as ProgressMetric)}
            >
              {Object.entries(metrics).map(([value, { label }]) => (
                <option key={value} value={value}>
                  {label}
                </option>
              ))}
            </select>
          </label>
        </div>
        {report.data ? (
          <TrendChart
            title={metrics[metric].label}
            unit={metrics[metric].unit}
            kind="bar"
            points={report.data.rows.map((row) => ({ date: row.date, value: row[metric] }))}
          />
        ) : (
          <Status isLoading={report.isLoading} error={report.error} />
        )}
      </div>
      <div className="card stack">
        <h2>Вага</h2>
        {report.data && (
          <TrendChart
            title="Вага"
            unit="кг"
            kind="line"
            points={report.data.rows.map((row) => ({ date: row.date, value: row.weightKg }))}
          />
        )}
        <form className="filters compact" onSubmit={handleWeightSubmit}>
          <label>
            Дата
            <input name="date" type="date" max={today()} defaultValue={today()} required />
          </label>
          <label>
            Вага, кг
            <input name="weightKg" type="number" min={20} max={400} step={0.1} required />
          </label>
          <button disabled={change.isSubmitting}>Записати вагу</button>
        </form>
        {weights.data && weights.data.length > 0 && (
          <details>
            <summary>Записи ваги</summary>
            <ul className="rows">
              {weights.data.toReversed().map((entry) => (
                <li key={entry.date}>
                  <span>
                    {formatDate(entry.date)}: {formatNumber(entry.weightKg)} кг
                  </span>
                  <button
                    type="button"
                    className="link danger"
                    disabled={change.isSubmitting}
                    onClick={() =>
                      handleDelete(
                        `weight/${entry.date}`,
                        `Видалити вагу за ${formatDate(entry.date)}?`,
                      )
                    }
                  >
                    Видалити
                  </button>
                </li>
              ))}
            </ul>
          </details>
        )}
      </div>
      <div className="card stack">
        <h2>Виконані тренування</h2>
        {!sessions.data && <Status isLoading={sessions.isLoading} error={sessions.error} />}
        {sessions.data?.length === 0 && (
          <p className="muted">
            За цей період записів немає. <Link to="/workouts">Обери тренування</Link> і запиши
            результат.
          </p>
        )}
        <ul className="rows">
          {sessions.data?.map((session) => (
            <li key={session.id}>
              <span>
                <Link to={`/workouts/${session.workoutId}`}>{session.workoutTitle}</Link>
                <small>
                  {formatDateTime(session.completedAt)} · {session.durationMinutes} хв ·{' '}
                  {formatNumber(session.caloriesBurned)} ккал
                </small>
              </span>
              <button
                type="button"
                className="link danger"
                disabled={change.isSubmitting}
                onClick={() =>
                  handleDelete(`sessions/${session.id}`, `Видалити «${session.workoutTitle}»?`)
                }
              >
                Видалити
              </button>
            </li>
          ))}
        </ul>
      </div>
    </section>
  )
}
