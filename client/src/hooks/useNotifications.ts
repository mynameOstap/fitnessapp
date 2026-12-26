import { useEffect } from 'react'
import { useSession } from '../api/session'
import type { NotificationList } from '../api/types'
import { useApi } from './useApi'

const refreshInterval = 30_000

export function useNotifications() {
  const session = useSession()
  const notifications = useApi<NotificationList>(session ? 'notifications' : null)
  const { reload } = notifications

  useEffect(() => {
    const timer = setInterval(reload, refreshInterval)
    return () => clearInterval(timer)
  }, [reload])

  return notifications
}

export type NotificationsState = ReturnType<typeof useNotifications>
