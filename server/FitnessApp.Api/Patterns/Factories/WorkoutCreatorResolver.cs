using FitnessApp.Api.Models.Enums;

namespace FitnessApp.Api.Patterns.Factories;

public class WorkoutCreatorResolver(IEnumerable<WorkoutCreator> creators)
{
    private readonly Dictionary<WorkoutType, WorkoutCreator> creatorsByType =
        creators.ToDictionary(creator => creator.Type);

    public WorkoutCreator Resolve(WorkoutType type) => creatorsByType[type];
}
