using FitnessApp.Api.Models;

namespace FitnessApp.Api.Patterns.Strategies;

public class AverageCalorieStrategy : ICalorieStrategy
{
    private const double AverageWeightKg = 70;

    public bool CanCalculate(User user) => true;

    public double Calculate(User user, double metValue, int durationMinutes)
    {
        return metValue * 3.5 * AverageWeightKg / 200 * durationMinutes;
    }
}
