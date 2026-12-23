import type { FormEvent } from 'react'
import { Link } from 'react-router'
import { api } from '../api/client'
import type { Program } from '../api/types'
import Options from '../components/Options'
import ProgramCard from '../components/ProgramCard'
import Status from '../components/Status'
import { useApi } from '../hooks/useApi'
import { useSubmit } from '../hooks/useSubmit'
import { difficultyLabels, goalLabels } from '../labels'

export default function ProgramsPage() {
  const { data, error, isLoading, reload } = useApi<Program[]>('programs')
  const generation = useSubmit()
  const removal = useSubmit()

  function handleGenerate(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const form = new FormData(event.currentTarget)
    const body = {
      goal: form.get('goal'),
      difficulty: form.get('difficulty'),
      daysPerWeek: Number(form.get('daysPerWeek')),
      durationWeeks: Number(form.get('durationWeeks')),
    }

    void generation.submit(async () => {
      await api<Program>('programs/generate', { method: 'POST', body })
      reload()
    })
  }

  function handleDelete(program: Program) {
    if (!window.confirm(`Видалити «${program.title}»?`)) {
      return
    }

    void removal.submit(async () => {
      await api<void>(`programs/${program.id}`, { method: 'DELETE' })
      reload()
    })
  }

  return (
    <section>
      <div className="title-row">
        <h1>Мої програми</h1>
        <Link className="button secondary" to="/programs/new">
          Скласти вручну
        </Link>
      </div>
      <form className="card generator" onSubmit={handleGenerate}>
        <h2>Підібрати програму під ціль</h2>
        <div className="filters">
          <label>
            Ціль
            <select name="goal">
              <Options labels={goalLabels} />
            </select>
          </label>
          <label>
            Рівень
            <select name="difficulty">
              <Options labels={difficultyLabels} />
            </select>
          </label>
          <label>
            Днів на тиждень
            <input name="daysPerWeek" type="number" min={1} max={6} defaultValue={3} required />
          </label>
          <label>
            Тижнів
            <input name="durationWeeks" type="number" min={1} max={52} defaultValue={8} required />
          </label>
          <button disabled={generation.isSubmitting}>Підібрати</button>
        </div>
        <Status isLoading={false} error={generation.error} />
      </form>
      <Status isLoading={false} error={removal.error} />
      {!data && <Status isLoading={isLoading} error={error} />}
      {data?.length === 0 && (
        <p className="muted">Програм ще немає. Підбери готову або склади власну.</p>
      )}
      {data?.map((program) => (
        <ProgramCard
          key={program.id}
          program={program}
          isDeleting={removal.isSubmitting}
          onDelete={() => handleDelete(program)}
        />
      ))}
    </section>
  )
}
