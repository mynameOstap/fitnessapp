interface PeriodSelectProps {
  days: number
  onChange: (days: number) => void
}

const periods = [7, 30, 90, 365]

export default function PeriodSelect({ days, onChange }: PeriodSelectProps) {
  return (
    <label className="inline">
      Період
      <select value={days} onChange={(event) => onChange(Number(event.target.value))}>
        {periods.map((value) => (
          <option key={value} value={value}>
            {value} днів
          </option>
        ))}
      </select>
    </label>
  )
}
