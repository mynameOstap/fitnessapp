using FitnessApp.Api.Contracts;
using FitnessApp.Api.Exceptions;
using FitnessApp.Api.Models;
using FitnessApp.Api.Models.Enums;

namespace FitnessApp.Api.Patterns.Builders;

public class TrainingProgramDirector
{
    private const int DaysInWeek = 7;

    public TrainingProgram BuildPersonal(
        ITrainingProgramBuilder builder,
        int userId,
        GenerateProgramRequest request,
        IReadOnlyCollection<Workout> library)
    {
        var goal = request.Goal!.Value;
        var difficulty = request.Difficulty!.Value;
        var suitable = library.Where(workout => workout.Difficulty <= difficulty).ToList();

        if (suitable.Count == 0)
        {
            throw new BusinessRuleException("У бібліотеці немає тренувань для обраного рівня.");
        }

        builder
            .ForUser(userId)
            .WithTitle(GetTitle(goal))
            .WithGoal(goal)
            .WithDifficulty(difficulty)
            .WithDuration(request.DurationWeeks);

        var sequence = GetTypeSequence(goal);
        var usedByType = new Dictionary<WorkoutType, int>();

        for (var index = 0; index < request.DaysPerWeek; index++)
        {
            var type = sequence[index % sequence.Length];
            var used = usedByType.GetValueOrDefault(type);
            usedByType[type] = used + 1;

            var candidates = SelectCandidates(suitable, type);
            builder.AddWorkout(candidates[used % candidates.Count].Id, GetDay(index, request.DaysPerWeek));
        }

        return builder.Build();
    }

    private static List<Workout> SelectCandidates(List<Workout> suitable, WorkoutType type)
    {
        var sameType = suitable.Where(workout => workout.Type == type).ToList();
        var candidates = sameType.Count > 0 ? sameType : suitable;
        var highestLevel = candidates.Max(workout => workout.Difficulty);

        return candidates
            .Where(workout => workout.Difficulty == highestLevel)
            .OrderBy(workout => workout.Id)
            .ToList();
    }

    private static DayOfWeek GetDay(int index, int daysPerWeek)
    {
        var offset = index * DaysInWeek / daysPerWeek;

        return (DayOfWeek)(((int)DayOfWeek.Monday + offset) % DaysInWeek);
    }

    private static WorkoutType[] GetTypeSequence(ProgramGoal goal) => goal switch
    {
        ProgramGoal.WeightLoss => [WorkoutType.Cardio, WorkoutType.Strength, WorkoutType.Cardio],
        ProgramGoal.MuscleGain => [WorkoutType.Strength, WorkoutType.Strength, WorkoutType.Cardio],
        ProgramGoal.Flexibility => [WorkoutType.Yoga, WorkoutType.Yoga, WorkoutType.Cardio],
        _ => [WorkoutType.Cardio, WorkoutType.Strength, WorkoutType.Yoga]
    };

    private static string GetTitle(ProgramGoal goal) => goal switch
    {
        ProgramGoal.WeightLoss => "Програма для схуднення",
        ProgramGoal.MuscleGain => "Програма для набору м'язів",
        ProgramGoal.Flexibility => "Програма для гнучкості",
        _ => "Програма для загальної форми"
    };
}
