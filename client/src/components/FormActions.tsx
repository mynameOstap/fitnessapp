interface FormActionsProps {
  isEditing: boolean
  isSubmitting: boolean
  onCancel: () => void
}

export default function FormActions({ isEditing, isSubmitting, onCancel }: FormActionsProps) {
  return (
    <div className="actions">
      <button disabled={isSubmitting}>{isEditing ? 'Зберегти зміни' : 'Додати'}</button>
      {isEditing && (
        <button type="button" className="secondary" onClick={onCancel}>
          Скасувати
        </button>
      )}
    </div>
  )
}
