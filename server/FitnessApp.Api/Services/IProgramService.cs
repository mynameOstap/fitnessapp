using FitnessApp.Api.Contracts;

namespace FitnessApp.Api.Services;

public interface IProgramService
{
    Task<IReadOnlyList<ProgramResponse>> GetAllAsync(int userId, CancellationToken cancellationToken);
    Task<ProgramResponse> GetAsync(int userId, int id, CancellationToken cancellationToken);
    Task<ProgramResponse> CreateAsync(int userId, SaveProgramRequest request, CancellationToken cancellationToken);
    Task<ProgramResponse> GenerateAsync(int userId, GenerateProgramRequest request, CancellationToken cancellationToken);
    Task<ProgramResponse> UpdateAsync(int userId, int id, SaveProgramRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int userId, int id, CancellationToken cancellationToken);
}
