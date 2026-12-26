import { useCallback, useEffect, useState } from 'react'
import { api, getErrorMessage } from '../api/client'

interface ApiState<T> {
  path: string | null
  data: T | null
  error: string | null
}

export function useApi<T>(path: string | null) {
  const [state, setState] = useState<ApiState<T>>({ path: null, data: null, error: null })
  const [version, setVersion] = useState(0)

  useEffect(() => {
    if (path === null) {
      return
    }

    const controller = new AbortController()

    api<T>(path, { signal: controller.signal })
      .then((data) => setState({ path, data, error: null }))
      .catch((error: unknown) => {
        if (!controller.signal.aborted) {
          setState((current) => ({
            path,
            data: current.path === path ? current.data : null,
            error: getErrorMessage(error),
          }))
        }
      })

    return () => controller.abort()
  }, [path, version])

  const reload = useCallback(() => setVersion((value) => value + 1), [])

  return {
    data: path === null ? null : state.data,
    error: state.error,
    isLoading: path !== null && state.path !== path,
    reload,
  }
}
