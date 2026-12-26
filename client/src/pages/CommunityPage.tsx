import { useState } from 'react'
import { api } from '../api/client'
import type { Achievement, ActivityMetric, Challenge } from '../api/types'
import ChallengeCard from '../components/ChallengeCard'
import LeaderboardTable from '../components/LeaderboardTable'
import Options from '../components/Options'
import PeriodSelect from '../components/PeriodSelect'
import PopularWorkouts from '../components/PopularWorkouts'
import Status from '../components/Status'
import { formatDateTime, formatNumber, getPeriodStart } from '../format'
import { useApi } from '../hooks/useApi'
import { useSubmit } from '../hooks/useSubmit'
import { metricLabels } from '../labels'

export default function CommunityPage() {
  const [days, setDays] = useState(30)
  const [metric, setMetric] = useState<ActivityMetric>('WorkoutsCompleted')
  const challenges = useApi<Challenge[]>('challenges')
  const achievements = useApi<Achievement[]>('achievements')
  const participation = useSubmit()

  function handleToggle(challenge: Challenge) {
    if (challenge.isJoined && !window.confirm(`Вийти з челенджу «${challenge.title}»?`)) {
      return
    }

    void participation.submit(async () => {
      await api<unknown>(`challenges/${challenge.id}/join`, {
        method: challenge.isJoined ? 'DELETE' : 'POST',
      })
      challenges.reload()
    })
  }

  return (
    <section className="stack">
      <h1>Спільнота</h1>
      <h2>Челенджі</h2>
      <Status isLoading={challenges.isLoading} error={challenges.error ?? participation.error} />
      {challenges.data?.length === 0 && <p className="muted">Челенджів ще немає.</p>}
      <div className="grid">
        {challenges.data?.map((challenge) => (
          <ChallengeCard
            key={challenge.id}
            challenge={challenge}
            isSubmitting={participation.isSubmitting}
            onToggle={() => handleToggle(challenge)}
          />
        ))}
      </div>
      <h2>Досягнення</h2>
      <Status isLoading={achievements.isLoading} error={achievements.error} />
      <div className="grid">
        {achievements.data?.map((achievement) => (
          <article
            key={achievement.id}
            className={`card stack ${achievement.earnedAt ? 'earned' : ''}`}
          >
            <div>
              <h3>{achievement.title}</h3>
              <p>{achievement.description}</p>
            </div>
            {achievement.earnedAt ? (
              <p className="meta">Отримано {formatDateTime(achievement.earnedAt)}</p>
            ) : (
              <label>
                {formatNumber(achievement.progress)} з {formatNumber(achievement.threshold)}
                <progress value={achievement.progress} max={achievement.threshold} />
              </label>
            )}
          </article>
        ))}
      </div>
      <div className="title-row">
        <h2>Рейтинг</h2>
        <div className="actions">
          <label className="inline">
            Показник
            <select
              value={metric}
              onChange={(event) => setMetric(event.target.value as ActivityMetric)}
            >
              <Options labels={metricLabels} />
            </select>
          </label>
          <PeriodSelect days={days} onChange={setDays} />
        </div>
      </div>
      <LeaderboardTable path={`leaderboard?metric=${metric}&from=${getPeriodStart(days)}`} />
      <h2>Найпопулярніші тренування</h2>
      <PopularWorkouts days={days} />
    </section>
  )
}
