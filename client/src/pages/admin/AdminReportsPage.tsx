import { useState } from 'react'
import type { ActivityRow, Report } from '../../api/types'
import PeriodSelect from '../../components/PeriodSelect'
import PopularWorkouts from '../../components/PopularWorkouts'
import StatTiles from '../../components/StatTiles'
import Status from '../../components/Status'
import TrendChart from '../../components/TrendChart'
import { getPeriodStart } from '../../format'
import { useApi } from '../../hooks/useApi'

export default function AdminReportsPage() {
  const [days, setDays] = useState(30)
  const { data, error, isLoading } = useApi<Report<ActivityRow>>(
    `reports/activity?from=${getPeriodStart(days)}`,
  )

  return (
    <>
      <div className="title-row">
        <h2>Середня активність користувачів</h2>
        <PeriodSelect days={days} onChange={setDays} />
      </div>
      {data ? (
        <>
          <StatTiles items={data.summary} />
          <div className="card stack">
            <h3>Тренування всіх користувачів по днях</h3>
            <TrendChart
              title="Тренування"
              unit="трен."
              kind="bar"
              points={data.rows.map((row) => ({ date: row.date, value: row.workouts }))}
            />
          </div>
        </>
      ) : (
        <Status isLoading={isLoading} error={error} />
      )}
      <h2>Найпопулярніші тренування</h2>
      <PopularWorkouts days={days} />
    </>
  )
}
