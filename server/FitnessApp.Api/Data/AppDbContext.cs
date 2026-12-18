using FitnessApp.Api.Data.Seed;
using FitnessApp.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Exercise> Exercises => Set<Exercise>();
    public DbSet<Workout> Workouts => Set<Workout>();
    public DbSet<WorkoutExercise> WorkoutExercises => Set<WorkoutExercise>();
    public DbSet<TrainingProgram> TrainingPrograms => Set<TrainingProgram>();
    public DbSet<ProgramWorkout> ProgramWorkouts => Set<ProgramWorkout>();
    public DbSet<WorkoutSession> WorkoutSessions => Set<WorkoutSession>();
    public DbSet<WeightEntry> WeightEntries => Set<WeightEntry>();
    public DbSet<Achievement> Achievements => Set<Achievement>();
    public DbSet<UserAchievement> UserAchievements => Set<UserAchievement>();
    public DbSet<Challenge> Challenges => Set<Challenge>();
    public DbSet<ChallengeParticipant> ChallengeParticipants => Set<ChallengeParticipant>();
    public DbSet<Reminder> Reminders => Set<Reminder>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<Enum>().HaveConversion<string>();
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasIndex(user => user.Email).IsUnique();
        modelBuilder.Entity<WeightEntry>().HasIndex(entry => new { entry.UserId, entry.Date }).IsUnique();
        modelBuilder.Entity<WorkoutSession>().HasIndex(session => new { session.UserId, session.CompletedAt });

        modelBuilder.Entity<WorkoutExercise>().HasKey(item => new { item.WorkoutId, item.ExerciseId });
        modelBuilder.Entity<UserAchievement>().HasKey(item => new { item.UserId, item.AchievementId });
        modelBuilder.Entity<ChallengeParticipant>().HasKey(item => new { item.ChallengeId, item.UserId });

        modelBuilder.Entity<WorkoutExercise>()
            .HasOne(item => item.Exercise)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProgramWorkout>()
            .HasOne(item => item.Workout)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<WorkoutSession>()
            .HasOne(session => session.Workout)
            .WithMany()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Reminder>()
            .HasOne(reminder => reminder.Workout)
            .WithMany()
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Exercise>().HasData(SeedData.Exercises);
        modelBuilder.Entity<Workout>().HasData(SeedData.Workouts);
        modelBuilder.Entity<WorkoutExercise>().HasData(SeedData.WorkoutExercises);
        modelBuilder.Entity<Achievement>().HasData(SeedData.Achievements);
        modelBuilder.Entity<Challenge>().HasData(SeedData.Challenges);
    }
}
