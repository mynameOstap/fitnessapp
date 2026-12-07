using System.ComponentModel.DataAnnotations;
using FitnessApp.Api.Models.Enums;

namespace FitnessApp.Api.Contracts;

public record UpdateProfileRequest(
    [Required, StringLength(100, MinimumLength = 2)] string Name,
    [EnumDataType(typeof(Gender))] Gender? Gender,
    DateOnly? BirthDate,
    [Range(20, 400)] double? WeightKg,
    [Range(80, 260)] double? HeightCm) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        if (BirthDate > today.AddYears(-10) || BirthDate < today.AddYears(-120))
        {
            yield return new ValidationResult("Вік має бути від 10 до 120 років.", [nameof(BirthDate)]);
        }
    }
}

public record ProfileResponse(
    int Id,
    string Email,
    string Name,
    UserRole Role,
    Gender? Gender,
    DateOnly? BirthDate,
    int? Age,
    double? WeightKg,
    double? HeightCm);

public record UserSummaryResponse(int Id, string Email, string Name, UserRole Role, DateTime CreatedAt);
