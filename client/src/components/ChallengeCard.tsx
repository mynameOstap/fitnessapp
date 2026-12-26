import { useState } from 'react'
import type { Challenge } from '../api/types'
import { formatDate, formatNumber, today } from '../format'
import { metricLabels } from '../labels'
import LeaderboardTable from './LeaderboardTable'

interface ChallengeCardProps {
  challenge: Challenge
  isSubmitting: boolean
  onToggle: () => void
}

export default function ChallengeCard({ challenge, isSubmitting, onToggle }: ChallengeCardProps) {
  const [isOpen, setIsOpen] = useState(false)
  const isEnded = challenge.endDate < today()

  return (
    <article className="card stack">
      <div>
        <h3>{challenge.title}</h3>
        <p>{challenge.description}</p>
        <p className="meta">
          {formatDate(challenge.startDate)} – {formatDate(challenge.endDate)}
          {isEnded && ' · завершено'} · учасників: {challenge.participantCount}
        </p>
      </div>
      {challenge.isJoined && (
        <label>
          {metricLabels[challenge.metric]}: {formatNumber(challenge.progress)} з{' '}
          {formatNumber(challenge.targetValue)}
          {challenge.completedAt && ' · виконано'}
          <progress value={challenge.progress} max={challenge.targetValue} />
        </label>
      )}
      <div className="actions">
        {(challenge.isJoined || !isEnded) && (
          <button
            type="button"
            className={challenge.isJoined ? 'secondary' : undefined}
            disabled={isSubmitting}
            onClick={onToggle}
          >
            {challenge.isJoined ? 'Вийти' : 'Долучитися'}
          </button>
        )}
        <button
          type="button"
          className="link"
          aria-expanded={isOpen}
          onClick={() => setIsOpen(!isOpen)}
        >
          {isOpen ? 'Сховати учасників' : 'Показати учасників'}
        </button>
      </div>
      {isOpen && (
        <LeaderboardTable
          key={`${challenge.isJoined}-${challenge.participantCount}`}
          path={`challenges/${challenge.id}/leaderboard`}
        />
      )}
    </article>
  )
}
