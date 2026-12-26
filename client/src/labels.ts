import type {
  ActivityMetric,
  DayOfWeek,
  DifficultyLevel,
  Gender,
  ProgramGoal,
  WorkoutType,
} from './api/types'

export const workoutTypeLabels: Record<WorkoutType, string> = {
  Cardio: 'Кардіо',
  Strength: 'Силове',
  Yoga: 'Йога',
}

export const difficultyLabels: Record<DifficultyLevel, string> = {
  Beginner: 'Початковий',
  Intermediate: 'Середній',
  Advanced: 'Високий',
}

export const goalLabels: Record<ProgramGoal, string> = {
  WeightLoss: 'Схуднення',
  MuscleGain: 'Набір м’язів',
  Flexibility: 'Гнучкість',
  GeneralFitness: 'Загальна форма',
}

export const genderLabels: Record<Gender, string> = {
  Male: 'Чоловіча',
  Female: 'Жіноча',
  Other: 'Інша',
}

export const metricLabels: Record<ActivityMetric, string> = {
  WorkoutsCompleted: 'Тренування',
  CaloriesBurned: 'Калорії',
  MinutesTrained: 'Хвилини',
  ExercisesCompleted: 'Вправи',
}

export const dayLabels: Record<DayOfWeek, string> = {
  Monday: 'Понеділок',
  Tuesday: 'Вівторок',
  Wednesday: 'Середа',
  Thursday: 'Четвер',
  Friday: 'П’ятниця',
  Saturday: 'Субота',
  Sunday: 'Неділя',
}
