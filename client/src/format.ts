export function toIsoDate(date: Date) {
  const month = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')
  return `${date.getFullYear()}-${month}-${day}`
}

export function today() {
  return toIsoDate(new Date())
}

export function getPeriodStart(days: number) {
  const date = new Date()
  date.setDate(date.getDate() - days + 1)
  return toIsoDate(date)
}

export function formatNumber(value: number) {
  return value.toLocaleString('uk-UA', { maximumFractionDigits: 1 })
}

export function formatDate(isoDate: string) {
  const [year, month, day] = isoDate.split('-')
  return `${day}.${month}.${year}`
}

export function formatShortDate(isoDate: string) {
  return formatDate(isoDate).slice(0, 5)
}

export function formatDateTime(value: string) {
  return new Date(value).toLocaleString('uk-UA', { dateStyle: 'short', timeStyle: 'short' })
}
