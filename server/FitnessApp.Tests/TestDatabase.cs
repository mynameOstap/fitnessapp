using FitnessApp.Api.Data;
using FitnessApp.Api.Models;
using FitnessApp.Api.Models.Enums;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Tests;

public sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection connection = new("Data Source=:memory:");

    public TestDatabase()
    {
        connection.Open();
        Context = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(connection).Options);
        Context.Database.EnsureCreated();
    }

    public AppDbContext Context { get; }

    public User AddUser(string name = "Олена", UserRole role = UserRole.User)
    {
        var user = new User { Email = $"{Guid.NewGuid()}@fit.test", PasswordHash = "hash", Name = name, Role = role };
        Context.Users.Add(user);
        Context.SaveChanges();

        return user;
    }

    public WorkoutSession AddSession(User user, int workoutId = 1, int minutes = 30, int daysAgo = 0)
    {
        var session = new WorkoutSession
        {
            UserId = user.Id,
            WorkoutId = workoutId,
            DurationMinutes = minutes,
            ExercisesCompleted = 2,
            CaloriesBurned = 100,
            CompletedAt = DateTime.Today.AddDays(-daysAgo).ToUniversalTime()
        };
        Context.WorkoutSessions.Add(session);
        Context.SaveChanges();

        return session;
    }

    public void Dispose()
    {
        Context.Dispose();
        connection.Dispose();
    }
}
