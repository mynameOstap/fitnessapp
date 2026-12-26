import { useState } from 'react'
import { api } from '../api/client'
import { useApi } from './useApi'
import { useSubmit } from './useSubmit'

export function useCrud<T extends { id: number }>(path: string) {
  const list = useApi<T[]>(path)
  const { error, isSubmitting, submit } = useSubmit()
  const [editing, setEditing] = useState<T | null>(null)
  const [formKey, setFormKey] = useState(0)

  function edit(item: T | null) {
    setEditing(item)
    setFormKey((key) => key + 1)
  }

  function save(body: unknown) {
    void submit(async () => {
      await api<unknown>(editing ? `${path}/${editing.id}` : path, {
        method: editing ? 'PUT' : 'POST',
        body,
      })
      edit(null)
      list.reload()
    })
  }

  function remove(item: T, name: string) {
    if (!window.confirm(`Видалити «${name}»?`)) {
      return
    }

    void submit(async () => {
      await api<void>(`${path}/${item.id}`, { method: 'DELETE' })

      if (editing?.id === item.id) {
        edit(null)
      }

      list.reload()
    })
  }

  return {
    items: list.data,
    isLoading: list.isLoading,
    error: error ?? list.error,
    isSubmitting,
    editing,
    formKey,
    edit,
    save,
    remove,
  }
}
