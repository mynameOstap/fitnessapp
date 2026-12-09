using FitnessApp.Api.Contracts;

namespace FitnessApp.Api.Services;

public interface IWorkoutService
{
    Task<IReadOnlyList<WorkoutSummaryResponse>> GetAllAsync(WorkoutFilter filter, CancellationToken cancellationToken);
    Task<WorkoutDetailsResponse> GetAsync(int id, CancellationToken cancellationToken);
    Task<WorkoutDetailsResponse> CreateAsync(SaveWorkoutRequest request, CancellationToken cancellationToken);
    Task<WorkoutDetailsResponse> UpdateAsync(int id, SaveWorkoutRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
