import { useSyncExternalStore } from 'react'
import type { Session } from './types'

const storageKey = 'fitnessapp.session'
const listeners = new Set<() => void>()
let current = readSession()

function readSession(): Session | null {
  try {
    const session = JSON.parse(localStorage.getItem(storageKey) ?? 'null') as Session | null
    return session && new Date(session.expiresAt) > new Date() ? session : null
  } catch {
    return null
  }
}

function subscribe(listener: () => void) {
  listeners.add(listener)
  return () => listeners.delete(listener)
}

export function getSession() {
  return current
}

export function setSession(session: Session | null) {
  current = session

  if (session) {
    localStorage.setItem(storageKey, JSON.stringify(session))
  } else {
    localStorage.removeItem(storageKey)
  }

  listeners.forEach((listener) => listener())
}

export function useSession() {
  return useSyncExternalStore(subscribe, getSession)
}
