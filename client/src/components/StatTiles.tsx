import { formatNumber } from '../format'

interface StatTilesProps {
  items: { label: string; value: number | null }[]
}

export default function StatTiles({ items }: StatTilesProps) {
  return (
    <dl className="stats">
      {items.map((item) => (
        <div key={item.label} className="card">
          <dt>{item.label}</dt>
          <dd>{item.value === null ? '–' : formatNumber(item.value)}</dd>
        </div>
      ))}
    </dl>
  )
}
