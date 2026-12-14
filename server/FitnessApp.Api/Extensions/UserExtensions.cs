using FitnessApp.Api.Models;

namespace FitnessApp.Api.Extensions;

public static class UserExtensions
{
    public static int? GetAge(this User user)
    {
        if (user.BirthDate is not { } date)
        {
            return null;
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        var age = today.Year - date.Year;

        return date.AddYears(age) > today ? age - 1 : age;
    }
}
