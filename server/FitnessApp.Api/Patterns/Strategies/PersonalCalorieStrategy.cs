using FitnessApp.Api.Extensions;
using FitnessApp.Api.Models;
using FitnessApp.Api.Models.Enums;

namespace FitnessApp.Api.Patterns.Strategies;

public class PersonalCalorieStrategy : ICalorieStrategy
{
    private const double MinutesInDay = 1440;

    public bool CanCalculate(User user)
    {
        return user is { WeightKg: not null, HeightCm: not null, Gender: not null }
            && user.GetAge() is >= 18 and <= 100;
    }

    public double Calculate(User user, double metValue, int durationMinutes)
    {
        var genderOffset = user.Gender switch
        {
            Gender.Male => 5,
            Gender.Female => -161,
            _ => -78
        };
        var dailyRate = 10 * user.WeightKg!.Value
            + 6.25 * user.HeightCm!.Value
            - 5 * user.GetAge()!.Value
            + genderOffset;

        return dailyRate / MinutesInDay * metValue * durationMinutes;
    }
}
