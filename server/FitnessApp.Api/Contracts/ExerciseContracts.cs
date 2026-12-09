using System.ComponentModel.DataAnnotations;

namespace FitnessApp.Api.Contracts;

public record SaveExerciseRequest(
    [Required, StringLength(100, MinimumLength = 2)] string Name,
    [Required, StringLength(1000)] string Description,
    [Required, StringLength(50, MinimumLength = 2)] string MuscleGroup);

public record ExerciseResponse(int Id, string Name, string Description, string MuscleGroup);
