import type { FormEvent } from 'react'
import type { Challenge } from '../../api/types'
import AdminList from '../../components/AdminList'
import FormActions from '../../components/FormActions'
import Options from '../../components/Options'
import Status from '../../components/Status'
import { formatDate, formatNumber, today } from '../../format'
import { useCrud } from '../../hooks/useCrud'
import { metricLabels } from '../../labels'

export default function AdminChallengesPage() {
  const crud = useCrud<Challenge>('challenges')
  const { editing } = crud

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const form = Object.fromEntries(new FormData(event.currentTarget))
    crud.save({ ...form, targetValue: Number(form.targetValue) })
  }

  return (
    <>
      <form key={crud.formKey} className="card form" onSubmit={handleSubmit}>
        <h2>{editing ? 'Зміна челенджу' : 'Новий челендж'}</h2>
        <label>
          Назва
          <input
            name="title"
            defaultValue={editing?.title}
            minLength={3}
            maxLength={100}
            required
          />
        </label>
        <label>
          Опис
          <input
            name="description"
            defaultValue={editing?.description}
            maxLength={1000}
            required
          />
        </label>
        <div className="form-row">
          <label>
            Показник
            <select name="metric" defaultValue={editing?.metric}>
              <Options labels={metricLabels} />
            </select>
          </label>
          <label>
            Ціль
            <input
              name="targetValue"
              type="number"
              min={1}
              max={1000000}
              defaultValue={editing?.targetValue ?? 10}
              required
            />
          </label>
          <label>
            Початок
            <input
              name="startDate"
              type="date"
              defaultValue={editing?.startDate ?? today()}
              required
            />
          </label>
          <label>
            Завершення
            <input name="endDate" type="date" defaultValue={editing?.endDate} required />
          </label>
        </div>
        <Status isLoading={crud.isLoading} error={crud.error} />
        <FormActions
          isEditing={editing !== null}
          isSubmitting={crud.isSubmitting}
          onCancel={() => crud.edit(null)}
        />
      </form>
      {crud.items && (
        <AdminList
          items={crud.items}
          isSubmitting={crud.isSubmitting}
          onEdit={crud.edit}
          onDelete={(item) => crud.remove(item, item.title)}
          render={(item) => (
            <>
              {item.title}
              <small>
                {metricLabels[item.metric]}: {formatNumber(item.targetValue)} ·{' '}
                {formatDate(item.startDate)} – {formatDate(item.endDate)} · учасників:{' '}
                {item.participantCount}
              </small>
            </>
          )}
        />
      )}
    </>
  )
}
