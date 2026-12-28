# Діаграми класів

## Система в цілому

| Колір | Патерн |
|---|---|
| Коричневий | Factory Method |
| Помаранчевий | Builder |
| Блакитний | Strategy |
| Зелений | Observer |
| Жовтий | Template Method |
| Білий | Класи поза патернами |

```mermaid
classDiagram
    direction LR

    class WorkoutsController
    class ProgramsController
    class SessionsController
    class ReportsController

    class IWorkoutService {
        <<interface>>
        +CreateAsync(request)
        +UpdateAsync(id, request)
    }
    class IProgramService {
        <<interface>>
        +CreateAsync(userId, request)
        +GenerateAsync(userId, request)
    }
    class ISessionService {
        <<interface>>
        +CreateAsync(userId, request)
        +DeleteAsync(userId, id)
    }
    class WorkoutService
    class ProgramService
    class SessionService

    WorkoutsController --> IWorkoutService
    ProgramsController --> IProgramService
    SessionsController --> ISessionService
    IWorkoutService <|.. WorkoutService
    IProgramService <|.. ProgramService
    ISessionService <|.. SessionService

    class WorkoutCreatorResolver {
        +Resolve(type) WorkoutCreator
    }
    class WorkoutCreator {
        <<abstract>>
        +Create(request) Workout
        #CreateWorkout(request)* Workout
        #ValidateExercises(exercises)*
    }
    class CardioWorkoutCreator
    class StrengthWorkoutCreator
    class YogaWorkoutCreator
    WorkoutService --> WorkoutCreatorResolver
    WorkoutCreatorResolver o-- WorkoutCreator
    WorkoutCreator <|-- CardioWorkoutCreator
    WorkoutCreator <|-- StrengthWorkoutCreator
    WorkoutCreator <|-- YogaWorkoutCreator

    class TrainingProgramDirector {
        +BuildPersonal(builder, userId, request, library) TrainingProgram
    }
    class ITrainingProgramBuilder {
        <<interface>>
        +ForUser(userId)
        +WithTitle(title)
        +WithGoal(goal)
        +WithDifficulty(difficulty)
        +WithDuration(weeks)
        +AddWorkout(workoutId, day)
        +Build() TrainingProgram
    }
    class TrainingProgramBuilder
    ProgramService --> TrainingProgramDirector
    ProgramService ..> TrainingProgramBuilder
    TrainingProgramDirector ..> ITrainingProgramBuilder
    ITrainingProgramBuilder <|.. TrainingProgramBuilder

    class CalorieCalculator {
        +Calculate(user, metValue, minutes) double
    }
    class ICalorieStrategy {
        <<interface>>
        +CanCalculate(user) bool
        +Calculate(user, metValue, minutes) double
    }
    class PersonalCalorieStrategy
    class WeightCalorieStrategy
    class AverageCalorieStrategy
    SessionService --> CalorieCalculator
    CalorieCalculator o-- ICalorieStrategy
    ICalorieStrategy <|.. PersonalCalorieStrategy
    ICalorieStrategy <|.. WeightCalorieStrategy
    ICalorieStrategy <|.. AverageCalorieStrategy

    class ActivityPublisher {
        +NotifyAsync(userId)
    }
    class IActivityObserver {
        <<interface>>
        +OnActivityChangedAsync(userId)
    }
    class AchievementObserver
    class ChallengeObserver
    SessionService --> ActivityPublisher
    ActivityPublisher o-- IActivityObserver
    IActivityObserver <|.. AchievementObserver
    IActivityObserver <|.. ChallengeObserver

    class ReportGenerator~TRow~ {
        <<abstract>>
        +GenerateAsync(userId, period) ReportResponse
        #SelectSessions(sessions, userId)
        #BuildRowsAsync(report)*
        #BuildSummaryAsync(report)*
    }
    class ProgressReportGenerator
    class PopularWorkoutsReportGenerator
    class ActivityReportGenerator
    ReportsController --> ProgressReportGenerator
    ReportsController --> PopularWorkoutsReportGenerator
    ReportsController --> ActivityReportGenerator
    ReportGenerator <|-- ProgressReportGenerator
    ReportGenerator <|-- PopularWorkoutsReportGenerator
    ReportGenerator <|-- ActivityReportGenerator

    classDef neutral fill:#ffffff,stroke:#6b7280,color:#1a1a1a
    classDef factory fill:#d7b899,stroke:#7a4b21,color:#1a1a1a
    classDef builder fill:#ffc68a,stroke:#c25e00,color:#1a1a1a
    classDef strategy fill:#b5dcf5,stroke:#1f6f9f,color:#1a1a1a
    classDef observer fill:#bfe6c3,stroke:#2f7d3a,color:#1a1a1a
    classDef template fill:#fff0a3,stroke:#a08500,color:#1a1a1a

    class WorkoutsController:::neutral
    class ProgramsController:::neutral
    class SessionsController:::neutral
    class ReportsController:::neutral
    class IWorkoutService:::neutral
    class IProgramService:::neutral
    class ISessionService:::neutral
    class WorkoutService:::neutral
    class ProgramService:::neutral
    class SessionService:::neutral
    class WorkoutCreatorResolver:::factory
    class WorkoutCreator:::factory
    class CardioWorkoutCreator:::factory
    class StrengthWorkoutCreator:::factory
    class YogaWorkoutCreator:::factory
    class TrainingProgramDirector:::builder
    class ITrainingProgramBuilder:::builder
    class TrainingProgramBuilder:::builder
    class CalorieCalculator:::strategy
    class ICalorieStrategy:::strategy
    class PersonalCalorieStrategy:::strategy
    class WeightCalorieStrategy:::strategy
    class AverageCalorieStrategy:::strategy
    class ActivityPublisher:::observer
    class IActivityObserver:::observer
    class AchievementObserver:::observer
    class ChallengeObserver:::observer
    class ReportGenerator:::template
    class ProgressReportGenerator:::template
    class PopularWorkoutsReportGenerator:::template
    class ActivityReportGenerator:::template
```

## Навіщо кожен патерн

| Патерн | Задача в додатку | Що це дає |
|---|---|---|
| Factory Method | Створення тренувань різних типів | Кожен тип має власні правила вправ та інтенсивність. Новий тип – це новий клас. |
| Builder | Складання програми тренувань | Ручна і згенерована програми збираються однаковими кроками з однаковою перевіркою. |
| Strategy | Розрахунок калорій | Формула обирається за тим, які дані є в профілі. |
| Observer | Реакція на виконане тренування | Досягнення і челенджі оновлюються без змін у коді журналу тренувань. |
| Template Method | Формування звітів | Порядок побудови спільний, відрізняються лише рядки та підсумки. |

## Предметна область

```mermaid
classDiagram
    direction LR

    class User {
        +string Email
        +string Name
        +UserRole Role
        +Gender Gender
        +DateOnly BirthDate
        +double WeightKg
        +double HeightCm
    }
    class Exercise {
        +string Name
        +string MuscleGroup
    }
    class Workout {
        +string Title
        +WorkoutType Type
        +DifficultyLevel Difficulty
        +int DurationMinutes
        +double MetValue
    }
    class WorkoutExercise {
        +int Order
        +int Sets
        +int Repetitions
        +int DurationSeconds
    }
    class TrainingProgram {
        +string Title
        +ProgramGoal Goal
        +int DurationWeeks
    }
    class ProgramWorkout {
        +DayOfWeek DayOfWeek
    }
    class WorkoutSession {
        +DateTime CompletedAt
        +int DurationMinutes
        +int ExercisesCompleted
        +double CaloriesBurned
    }
    class WeightEntry {
        +DateOnly Date
        +double WeightKg
    }
    class Achievement {
        +string Title
        +ActivityMetric Metric
        +int Threshold
    }
    class UserAchievement {
        +DateTime EarnedAt
    }
    class Challenge {
        +string Title
        +ActivityMetric Metric
        +int TargetValue
        +DateOnly StartDate
        +DateOnly EndDate
    }
    class ChallengeParticipant {
        +double Progress
        +DateTime CompletedAt
        +UpdateProgress(progress)
    }
    class Reminder {
        +string Message
        +DayOfWeek DayOfWeek
        +TimeOnly Time
        +bool IsEnabled
    }
    class Notification {
        +NotificationType Type
        +string Title
        +DateTime ReadAt
    }

    Workout "1" *-- "*" WorkoutExercise
    WorkoutExercise "*" --> "1" Exercise
    User "1" *-- "*" TrainingProgram
    TrainingProgram "1" *-- "*" ProgramWorkout
    ProgramWorkout "*" --> "1" Workout
    User "1" *-- "*" WorkoutSession
    WorkoutSession "*" --> "1" Workout
    User "1" *-- "*" WeightEntry
    User "1" *-- "*" UserAchievement
    UserAchievement "*" --> "1" Achievement
    User "1" *-- "*" ChallengeParticipant
    Challenge "1" *-- "*" ChallengeParticipant
    User "1" *-- "*" Reminder
    Reminder "*" --> "0..1" Workout
    User "1" *-- "*" Notification

    classDef neutral fill:#ffffff,stroke:#6b7280,color:#1a1a1a
    class User:::neutral
    class Exercise:::neutral
    class Workout:::neutral
    class WorkoutExercise:::neutral
    class TrainingProgram:::neutral
    class ProgramWorkout:::neutral
    class WorkoutSession:::neutral
    class WeightEntry:::neutral
    class Achievement:::neutral
    class UserAchievement:::neutral
    class Challenge:::neutral
    class ChallengeParticipant:::neutral
    class Reminder:::neutral
    class Notification:::neutral
```
