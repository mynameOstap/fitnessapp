import {
  Bar,
  BarChart,
  CartesianGrid,
  Line,
  LineChart,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from 'recharts'
import { formatDate, formatNumber, formatShortDate } from '../format'

export interface TrendPoint {
  date: string
  value: number | null
}

interface TrendChartProps {
  title: string
  unit: string
  kind: 'bar' | 'line'
  points: TrendPoint[]
}

export default function TrendChart({ title, unit, kind, points }: TrendChartProps) {
  const filled = points.filter((point) => point.value !== null && (kind === 'line' || point.value > 0))
  const axes = (
    <>
      <CartesianGrid vertical={false} stroke="var(--line)" />
      <XAxis
        dataKey="date"
        tickFormatter={formatShortDate}
        minTickGap={24}
        tickLine={false}
        axisLine={{ stroke: 'var(--line)' }}
        tick={{ fill: 'var(--muted)', fontSize: 12 }}
      />
      <YAxis
        width={44}
        allowDecimals={kind === 'line'}
        domain={kind === 'line' ? ['dataMin - 1', 'dataMax + 1'] : undefined}
        tickFormatter={formatNumber}
        tickLine={false}
        axisLine={false}
        tick={{ fill: 'var(--muted)', fontSize: 12 }}
      />
      <Tooltip
        cursor={kind === 'line' ? { stroke: 'var(--muted)' } : { fill: 'var(--paper)' }}
        labelFormatter={(label) => formatDate(String(label))}
        formatter={(value) => [`${formatNumber(Number(value))} ${unit}`, title]}
        itemStyle={{ color: 'var(--ink)' }}
      />
    </>
  )

  if (filled.length === 0) {
    return <p className="muted">За цей період даних немає.</p>
  }

  return (
    <figure className="chart" aria-label={title}>
      <ResponsiveContainer width="100%" height={240}>
        {kind === 'line' ? (
          <LineChart data={points}>
            {axes}
            <Line
              dataKey="value"
              stroke="var(--brand)"
              strokeWidth={2}
              dot={{ r: 4, fill: 'var(--brand)', stroke: 'var(--surface)', strokeWidth: 2 }}
              connectNulls
              isAnimationActive={false}
            />
          </LineChart>
        ) : (
          <BarChart data={points}>
            {axes}
            <Bar
              dataKey="value"
              fill="var(--brand)"
              radius={[4, 4, 0, 0]}
              maxBarSize={24}
              isAnimationActive={false}
            />
          </BarChart>
        )}
      </ResponsiveContainer>
      <details>
        <summary>Показати таблицею</summary>
        <table>
          <thead>
            <tr>
              <th>Дата</th>
              <th>
                {title}, {unit}
              </th>
            </tr>
          </thead>
          <tbody>
            {filled.map((point) => (
              <tr key={point.date}>
                <td>{formatDate(point.date)}</td>
                <td>{formatNumber(point.value ?? 0)}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </details>
    </figure>
  )
}
