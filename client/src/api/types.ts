export type UserRole = 'User' | 'Admin'
export type Gender = 'Male' | 'Female' | 'Other'
export type WorkoutType = 'Cardio' | 'Strength' | 'Yoga'
export type DifficultyLevel = 'Beginner' | 'Intermediate' | 'Advanced'
export type ProgramGoal = 'WeightLoss' | 'MuscleGain' | 'Flexibility' | 'GeneralFitness'
export type DayOfWeek =
  | 'Monday'
  | 'Tuesday'
  | 'Wednesday'
  | 'Thursday'
  | 'Friday'
  | 'Saturday'
  | 'Sunday'

export interface Session {
  token: string
  expiresAt: string
  userId: number
  name: string
  role: UserRole
}

export interface Profile {
  id: number
  email: string
  name: string
  role: UserRole
  gender: Gender | null
  birthDate: string | null
  age: number | null
  weightKg: number | null
  heightCm: number | null
}

export interface WorkoutSummary {
  id: number
  title: string
  description: string
  type: WorkoutType
  difficulty: DifficultyLevel
  durationMinutes: number
  exerciseCount: number
}

export interface WorkoutExercise {
  exerciseId: number
  name: string
  description: string
  muscleGroup: string
  order: number
  sets: number
  repetitions: number | null
  durationSeconds: number | null
}

export interface WorkoutDetails extends Omit<WorkoutSummary, 'exerciseCount'> {
  metValue: number
  exercises: WorkoutExercise[]
}

export interface ProgramWorkout {
  workoutId: number
  title: string
  type: WorkoutType
  durationMinutes: number
  dayOfWeek: DayOfWeek
}

export interface Program {
  id: number
  title: string
  goal: ProgramGoal
  difficulty: DifficultyLevel
  durationWeeks: number
  weeklyMinutes: number
  createdAt: string
  workouts: ProgramWorkout[]
}
