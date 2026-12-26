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

export type ActivityMetric =
  | 'WorkoutsCompleted'
  | 'CaloriesBurned'
  | 'MinutesTrained'
  | 'ExercisesCompleted'

export type NotificationType = 'Reminder' | 'Achievement' | 'Challenge'

export interface WorkoutSession {
  id: number
  workoutId: number
  workoutTitle: string
  type: WorkoutType
  completedAt: string
  durationMinutes: number
  exercisesCompleted: number
  caloriesBurned: number
}

export interface WeightEntry {
  date: string
  weightKg: number
}

export interface Statistics {
  totalWorkouts: number
  totalMinutes: number
  totalExercises: number
  totalCalories: number
  weightChangeKg: number | null
}

export interface Report<TRow> {
  title: string
  from: string
  to: string
  summary: { label: string; value: number }[]
  rows: TRow[]
}

export interface ProgressRow {
  date: string
  workouts: number
  minutes: number
  calories: number
  weightKg: number | null
}

export interface PopularWorkoutRow {
  rank: number
  workoutId: number
  title: string
  type: WorkoutType
  sessions: number
  uniqueUsers: number
  averageMinutes: number
}

export interface ActivityRow {
  date: string
  activeUsers: number
  workouts: number
  averageMinutes: number
}

export interface Achievement {
  id: number
  title: string
  description: string
  metric: ActivityMetric
  threshold: number
  progress: number
  earnedAt: string | null
}

export interface LeaderboardEntry {
  rank: number
  name: string
  value: number
  isCurrentUser: boolean
}

export interface Leaderboard {
  top: LeaderboardEntry[]
  currentUser: LeaderboardEntry | null
}

export interface Challenge {
  id: number
  title: string
  description: string
  metric: ActivityMetric
  targetValue: number
  startDate: string
  endDate: string
  participantCount: number
  isJoined: boolean
  progress: number
  completedAt: string | null
}

export interface Reminder {
  id: number
  workoutId: number | null
  workoutTitle: string | null
  message: string
  dayOfWeek: DayOfWeek
  time: string
  isEnabled: boolean
}

export interface AppNotification {
  id: number
  type: NotificationType
  title: string
  message: string
  createdAt: string
  isRead: boolean
}

export interface NotificationList {
  unreadCount: number
  items: AppNotification[]
}

export interface Exercise {
  id: number
  name: string
  description: string
  muscleGroup: string
}

export interface UserSummary {
  id: number
  email: string
  name: string
  role: UserRole
  createdAt: string
}
