using System.ComponentModel.DataAnnotations;

namespace FitnessApp.Api.Contracts;

public record PeriodFilter(DateOnly? From, DateOnly? To) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (From > To)
        {
            yield return new ValidationResult("Початок періоду не може бути пізніше за кінець.", [nameof(From)]);
        }

        if (To == DateOnly.MaxValue)
        {
            yield return new ValidationResult("Некоректний кінець періоду.", [nameof(To)]);
        }
    }
}
