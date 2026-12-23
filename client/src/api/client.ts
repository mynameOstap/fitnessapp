import { getSession, setSession } from './session'

interface ProblemDetails {
  detail?: string
  errors?: Record<string, string[]>
}

type HttpMethod = 'GET' | 'POST' | 'PUT' | 'DELETE'

interface RequestOptions {
  method?: HttpMethod
  body?: unknown
  signal?: AbortSignal
}

export class ApiError extends Error {
  readonly status: number

  constructor(message: string, status: number) {
    super(message)
    this.status = status
  }
}

export async function api<T>(path: string, options: RequestOptions = {}): Promise<T> {
  const session = getSession()
  const headers = new Headers()

  if (options.body !== undefined) {
    headers.set('Content-Type', 'application/json')
  }

  if (session) {
    headers.set('Authorization', `Bearer ${session.token}`)
  }

  const response = await fetch(`/api/${path}`, {
    method: options.method ?? 'GET',
    headers,
    body: options.body === undefined ? undefined : JSON.stringify(options.body),
    signal: options.signal,
  })

  if (!response.ok) {
    if (response.status === 401 && session) {
      setSession(null)
    }

    throw new ApiError(await readErrorMessage(response), response.status)
  }

  return (response.status === 204 ? undefined : await response.json()) as T
}

export function getErrorMessage(error: unknown) {
  return error instanceof ApiError ? error.message : 'Не вдалося з’єднатися із сервером.'
}

async function readErrorMessage(response: Response) {
  const problem = (await response.json().catch(() => null)) as ProblemDetails | null

  if (problem?.detail) {
    return problem.detail
  }

  if (problem?.errors) {
    const messages = Object.values(problem.errors)
      .flat()
      .filter((message) => /[а-яіїєґ]/i.test(message))
    return messages.join(' ') || 'Перевір правильність заповнення полів.'
  }

  return response.status === 403
    ? 'Недостатньо прав для цієї дії.'
    : 'Сталася помилка. Спробуй ще раз.'
}
