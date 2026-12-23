interface StatusProps {
  isLoading: boolean
  error: string | null
}

export default function Status({ isLoading, error }: StatusProps) {
  if (isLoading) {
    return <p className="muted">Завантаження...</p>
  }

  return error ? (
    <p className="alert" role="alert">
      {error}
    </p>
  ) : null
}
