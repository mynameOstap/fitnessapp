import { useEffect, useState } from 'react'

type ApiStatus = 'loading' | 'online' | 'offline'

const statusLabels: Record<ApiStatus, string> = {
  loading: 'перевірка...',
  online: 'працює',
  offline: 'недоступний',
}

export default function App() {
  const [status, setStatus] = useState<ApiStatus>('loading')

  useEffect(() => {
    const controller = new AbortController()

    fetch('/api/health', { signal: controller.signal })
      .then((response) => setStatus(response.ok ? 'online' : 'offline'))
      .catch(() => {
        if (!controller.signal.aborted) {
          setStatus('offline')
        }
      })

    return () => controller.abort()
  }, [])

  return (
    <main>
      <h1>FitnessApp</h1>
      <p>Плануй тренування та відстежуй свій прогрес.</p>
      <p>Сервер: {statusLabels[status]}</p>
    </main>
  )
}
