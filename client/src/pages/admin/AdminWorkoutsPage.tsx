import type { WorkoutSummary } from '../../api/types'
import AdminList from '../../components/AdminList'
import Status from '../../components/Status'
import WorkoutForm from '../../components/WorkoutForm'
import { useCrud } from '../../hooks/useCrud'
import { difficultyLabels, workoutTypeLabels } from '../../labels'

export default function AdminWorkoutsPage() {
  const crud = useCrud<WorkoutSummary>('workouts')

  return (
    <>
      <WorkoutForm
        key={crud.formKey}
        workoutId={crud.editing?.id ?? null}
        error={crud.error}
        isSubmitting={crud.isSubmitting}
        onSave={crud.save}
        onCancel={() => crud.edit(null)}
      />
      {crud.items ? (
        <AdminList
          items={crud.items}
          isSubmitting={crud.isSubmitting}
          onEdit={crud.edit}
          onDelete={(item) => crud.remove(item, item.title)}
          render={(item) => (
            <>
              {item.title}
              <small>
                {workoutTypeLabels[item.type]} · {difficultyLabels[item.difficulty].toLowerCase()} ·{' '}
                {item.durationMinutes} хв
              </small>
            </>
          )}
        />
      ) : (
        <Status isLoading={crud.isLoading} error={null} />
      )}
    </>
  )
}
