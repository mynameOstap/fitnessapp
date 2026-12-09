using FitnessApp.Api.Contracts;

namespace FitnessApp.Api.Services;

public interface IExerciseService
{
    Task<IReadOnlyList<ExerciseResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<ExerciseResponse> CreateAsync(SaveExerciseRequest request, CancellationToken cancellationToken);
    Task<ExerciseResponse> UpdateAsync(int id, SaveExerciseRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
