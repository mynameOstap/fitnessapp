import type { ReactNode } from 'react'

interface AdminListProps<T> {
  items: T[]
  isSubmitting: boolean
  render: (item: T) => ReactNode
  onEdit: (item: T) => void
  onDelete: (item: T) => void
}

export default function AdminList<T extends { id: number }>({
  items,
  isSubmitting,
  render,
  onEdit,
  onDelete,
}: AdminListProps<T>) {
  return (
    <ul className="rows card">
      {items.map((item) => (
        <li key={item.id}>
          <span>{render(item)}</span>
          <span className="actions">
            <button type="button" className="link" onClick={() => onEdit(item)}>
              Змінити
            </button>
            <button
              type="button"
              className="link danger"
              disabled={isSubmitting}
              onClick={() => onDelete(item)}
            >
              Видалити
            </button>
          </span>
        </li>
      ))}
    </ul>
  )
}
