import type { FormEvent } from 'react'
import type { Exercise } from '../../api/types'
import AdminList from '../../components/AdminList'
import FormActions from '../../components/FormActions'
import Status from '../../components/Status'
import { useCrud } from '../../hooks/useCrud'

export default function AdminExercisesPage() {
  const crud = useCrud<Exercise>('exercises')
  const { editing } = crud

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    crud.save(Object.fromEntries(new FormData(event.currentTarget)))
  }

  return (
    <>
      <form key={crud.formKey} className="card form" onSubmit={handleSubmit}>
        <h2>{editing ? 'Зміна вправи' : 'Нова вправа'}</h2>
        <div className="form-row">
          <label>
            Назва
            <input
              name="name"
              defaultValue={editing?.name}
              minLength={2}
              maxLength={100}
              required
            />
          </label>
          <label>
            Група м’язів
            <input
              name="muscleGroup"
              defaultValue={editing?.muscleGroup}
              minLength={2}
              maxLength={50}
              required
            />
          </label>
        </div>
        <label>
          Опис
          <input
            name="description"
            defaultValue={editing?.description}
            maxLength={1000}
            required
          />
        </label>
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
          onDelete={(item) => crud.remove(item, item.name)}
          render={(item) => (
            <>
              {item.name}
              <small>{item.muscleGroup}</small>
            </>
          )}
        />
      )}
    </>
  )
}
