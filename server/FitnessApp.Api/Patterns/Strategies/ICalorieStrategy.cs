using FitnessApp.Api.Models;

namespace FitnessApp.Api.Patterns.Strategies;

public interface ICalorieStrategy
{
    bool CanCalculate(User user);
    double Calculate(User user, double metValue, int durationMinutes);
}
