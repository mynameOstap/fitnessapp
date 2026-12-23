import { useState } from 'react'
import { getErrorMessage } from '../api/client'

export function useSubmit() {
  const [error, setError] = useState<string | null>(null)
  const [isSubmitting, setIsSubmitting] = useState(false)

  async function submit(action: () => Promise<void>) {
    setError(null)
    setIsSubmitting(true)

    try {
      await action()
    } catch (reason) {
      setError(getErrorMessage(reason))
    } finally {
      setIsSubmitting(false)
    }
  }

  return { error, isSubmitting, submit }
}
