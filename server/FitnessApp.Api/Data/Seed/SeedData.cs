using FitnessApp.Api.Models;
using FitnessApp.Api.Models.Enums;

namespace FitnessApp.Api.Data.Seed;

public static class SeedData
{
    public static readonly Exercise[] Exercises =
    [
        new() { Id = 1, Name = "Біг на місці", Description = "Біг у помірному темпі з високим підніманням колін.", MuscleGroup = "Ноги" },
        new() { Id = 2, Name = "Стрибки «зірочка»", Description = "Стрибки з одночасним розведенням рук і ніг.", MuscleGroup = "Усе тіло" },
        new() { Id = 3, Name = "Берпі", Description = "Присідання, упор лежачи та стрибок угору.", MuscleGroup = "Усе тіло" },
        new() { Id = 4, Name = "Віджимання", Description = "Згинання рук в упорі лежачи з рівною спиною.", MuscleGroup = "Груди" },
        new() { Id = 5, Name = "Присідання", Description = "Присідання до паралелі стегон із підлогою.", MuscleGroup = "Ноги" },
        new() { Id = 6, Name = "Випади", Description = "Почергові кроки вперед зі згинанням колін.", MuscleGroup = "Ноги" },
        new() { Id = 7, Name = "Планка", Description = "Утримання рівного положення тіла на передпліччях.", MuscleGroup = "Прес" },
        new() { Id = 8, Name = "Тяга гантелей у нахилі", Description = "Підтягування гантелей до пояса з рівною спиною.", MuscleGroup = "Спина" },
        new() { Id = 9, Name = "Собака мордою вниз", Description = "Упор на руки й ноги з піднятим угору тазом.", MuscleGroup = "Спина" },
        new() { Id = 10, Name = "Поза воїна", Description = "Широкий випад із витягнутими руками.", MuscleGroup = "Ноги" },
        new() { Id = 11, Name = "Поза дерева", Description = "Баланс на одній нозі зі з'єднаними долонями.", MuscleGroup = "Баланс" },
        new() { Id = 12, Name = "Поза дитини", Description = "Розслаблення спини сидячи на п'ятах із нахилом уперед.", MuscleGroup = "Спина" }
    ];

    public static readonly Workout[] Workouts =
    [
        new() { Id = 1, Title = "Легке кардіо", Description = "Спокійне тренування для початку дня.", Type = WorkoutType.Cardio, Difficulty = DifficultyLevel.Beginner, DurationMinutes = 20, MetValue = 5.0 },
        new() { Id = 2, Title = "Інтервальне кардіо", Description = "Чергування інтенсивної роботи та відпочинку.", Type = WorkoutType.Cardio, Difficulty = DifficultyLevel.Advanced, DurationMinutes = 30, MetValue = 8.0 },
        new() { Id = 3, Title = "Силове для початківців", Description = "Базові вправи з власною вагою.", Type = WorkoutType.Strength, Difficulty = DifficultyLevel.Beginner, DurationMinutes = 30, MetValue = 3.5 },
        new() { Id = 4, Title = "Силове на все тіло", Description = "Опрацювання основних груп м'язів із гантелями.", Type = WorkoutType.Strength, Difficulty = DifficultyLevel.Intermediate, DurationMinutes = 45, MetValue = 5.0 },
        new() { Id = 5, Title = "Ранкова йога", Description = "М'яка розтяжка та дихання.", Type = WorkoutType.Yoga, Difficulty = DifficultyLevel.Beginner, DurationMinutes = 25, MetValue = 2.5 },
        new() { Id = 6, Title = "Силова йога", Description = "Динамічна послідовність поз на витривалість.", Type = WorkoutType.Yoga, Difficulty = DifficultyLevel.Intermediate, DurationMinutes = 40, MetValue = 4.0 }
    ];

    public static readonly WorkoutExercise[] WorkoutExercises =
    [
        new() { WorkoutId = 1, ExerciseId = 1, Order = 1, Sets = 3, DurationSeconds = 120 },
        new() { WorkoutId = 1, ExerciseId = 2, Order = 2, Sets = 3, DurationSeconds = 45 },
        new() { WorkoutId = 2, ExerciseId = 1, Order = 1, Sets = 4, DurationSeconds = 60 },
        new() { WorkoutId = 2, ExerciseId = 2, Order = 2, Sets = 4, DurationSeconds = 45 },
        new() { WorkoutId = 2, ExerciseId = 3, Order = 3, Sets = 4, Repetitions = 12 },
        new() { WorkoutId = 3, ExerciseId = 5, Order = 1, Sets = 3, Repetitions = 12 },
        new() { WorkoutId = 3, ExerciseId = 4, Order = 2, Sets = 3, Repetitions = 8 },
        new() { WorkoutId = 3, ExerciseId = 7, Order = 3, Sets = 3, DurationSeconds = 30 },
        new() { WorkoutId = 4, ExerciseId = 5, Order = 1, Sets = 4, Repetitions = 15 },
        new() { WorkoutId = 4, ExerciseId = 6, Order = 2, Sets = 3, Repetitions = 12 },
        new() { WorkoutId = 4, ExerciseId = 8, Order = 3, Sets = 4, Repetitions = 12 },
        new() { WorkoutId = 4, ExerciseId = 4, Order = 4, Sets = 4, Repetitions = 12 },
        new() { WorkoutId = 5, ExerciseId = 9, Order = 1, Sets = 2, DurationSeconds = 60 },
        new() { WorkoutId = 5, ExerciseId = 11, Order = 2, Sets = 2, DurationSeconds = 45 },
        new() { WorkoutId = 5, ExerciseId = 12, Order = 3, Sets = 2, DurationSeconds = 90 },
        new() { WorkoutId = 6, ExerciseId = 9, Order = 1, Sets = 3, DurationSeconds = 60 },
        new() { WorkoutId = 6, ExerciseId = 10, Order = 2, Sets = 3, DurationSeconds = 60 },
        new() { WorkoutId = 6, ExerciseId = 7, Order = 3, Sets = 3, DurationSeconds = 60 }
    ];

    public static readonly Achievement[] Achievements =
    [
        new() { Id = 1, Title = "Перший крок", Description = "Виконай перше тренування.", Metric = ActivityMetric.WorkoutsCompleted, Threshold = 1 },
        new() { Id = 2, Title = "Стабільність", Description = "Виконай 10 тренувань.", Metric = ActivityMetric.WorkoutsCompleted, Threshold = 10 },
        new() { Id = 3, Title = "Спалювач калорій", Description = "Спали 5000 ккал.", Metric = ActivityMetric.CaloriesBurned, Threshold = 5000 },
        new() { Id = 4, Title = "Марафонець", Description = "Тренуйся 1000 хвилин.", Metric = ActivityMetric.MinutesTrained, Threshold = 1000 },
        new() { Id = 5, Title = "Сотня", Description = "Виконай 100 вправ.", Metric = ActivityMetric.ExercisesCompleted, Threshold = 100 }
    ];

    public static readonly Challenge[] Challenges =
    [
        new() { Id = 1, Title = "Активний січень", Description = "Виконай 12 тренувань за січень.", Metric = ActivityMetric.WorkoutsCompleted, TargetValue = 12, StartDate = new DateOnly(2027, 1, 1), EndDate = new DateOnly(2027, 1, 31) },
        new() { Id = 2, Title = "Зимовий жироспал", Description = "Спали 6000 ккал до кінця зими.", Metric = ActivityMetric.CaloriesBurned, TargetValue = 6000, StartDate = new DateOnly(2027, 1, 1), EndDate = new DateOnly(2027, 2, 28) }
    ];
}
