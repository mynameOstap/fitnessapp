using FitnessApp.Api.Models;
using FitnessApp.Api.Models.Enums;
using FitnessApp.Api.Patterns.Strategies;

namespace FitnessApp.Tests;

public class CalorieCalculatorTests
{
    private readonly CalorieCalculator calculator = new(
        [new PersonalCalorieStrategy(), new WeightCalorieStrategy(), new AverageCalorieStrategy()]);

    [Fact]
    public void Calculate_UsesAverageWeightForEmptyProfile()
    {
        Assert.Equal(122.5, calculator.Calculate(CreateUser(), 5, 20));
    }

    [Fact]
    public void Calculate_UsesWeightWhenOnlyWeightIsKnown()
    {
        var user = CreateUser();
        user.WeightKg = 80;

        Assert.Equal(140, calculator.Calculate(user, 5, 20));
    }

    [Theory]
    [InlineData(Gender.Male, 296.7)]
    [InlineData(Gender.Female, 269)]
    public void Calculate_UsesFullProfile(Gender gender, double expected)
    {
        var user = CreateFullUser(gender, 30);

        Assert.Equal(expected, calculator.Calculate(user, 8, 30));
    }

    [Fact]
    public void Calculate_UsesWeightForMinors()
    {
        Assert.Equal(140, calculator.Calculate(CreateFullUser(Gender.Male, 15), 5, 20));
    }

    private static User CreateUser()
    {
        return new User { Email = "user@fit.test", PasswordHash = "hash", Name = "Олена" };
    }

    private static User CreateFullUser(Gender gender, int age)
    {
        var user = CreateUser();
        user.Gender = gender;
        user.WeightKg = 80;
        user.HeightCm = 180;
        user.BirthDate = DateOnly.FromDateTime(DateTime.Today).AddYears(-age).AddDays(-1);

        return user;
    }
}
