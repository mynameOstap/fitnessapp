using FitnessApp.Api.Models;

namespace FitnessApp.Api.Patterns.Strategies;

public class CalorieCalculator(IEnumerable<ICalorieStrategy> strategies)
{
    public double Calculate(User user, double metValue, int durationMinutes)
    {
        var strategy = strategies.First(item => item.CanCalculate(user));

        return Math.Round(strategy.Calculate(user, metValue, durationMinutes), 1);
    }
}
