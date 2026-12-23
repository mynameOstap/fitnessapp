interface OptionsProps {
  labels: Record<string, string>
}

export default function Options({ labels }: OptionsProps) {
  return Object.entries(labels).map(([value, label]) => (
    <option key={value} value={value}>
      {label}
    </option>
  ))
}
