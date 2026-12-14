using FitnessApp.Api.Models;

namespace FitnessApp.Api.Patterns.Strategies;

public class WeightCalorieStrategy : ICalorieStrategy
{
    public bool CanCalculate(User user) => user.WeightKg.HasValue;

    public double Calculate(User user, double metValue, int durationMinutes)
    {
        return metValue * 3.5 * user.WeightKg!.Value / 200 * durationMinutes;
    }
}
