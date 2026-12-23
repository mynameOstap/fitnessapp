import { useCallback, useEffect, useState } from 'react'
import { api, getErrorMessage } from '../api/client'

interface ApiState<T> {
  path: string | null
  data: T | null
  error: string | null
}

export function useApi<T>(path: string) {
  const [state, setState] = useState<ApiState<T>>({ path: null, data: null, error: null })
  const [version, setVersion] = useState(0)

  useEffect(() => {
    const controller = new AbortController()

    api<T>(path, { signal: controller.signal })
      .then((data) => setState({ path, data, error: null }))
      .catch((error: unknown) => {
        if (!controller.signal.aborted) {
          setState({ path, data: null, error: getErrorMessage(error) })
        }
      })

    return () => controller.abort()
  }, [path, version])

  const reload = useCallback(() => setVersion((value) => value + 1), [])

  return { data: state.data, error: state.error, isLoading: state.path !== path, reload }
}
