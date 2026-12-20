using System.Text.Json.Serialization;
using FitnessApp.Api.Background;
using FitnessApp.Api.Data;
using FitnessApp.Api.Data.Seed;
using FitnessApp.Api.Exceptions;
using FitnessApp.Api.Extensions;
using FitnessApp.Api.Options;
using FitnessApp.Api.Patterns.Builders;
using FitnessApp.Api.Patterns.Factories;
using FitnessApp.Api.Patterns.Observers;
using FitnessApp.Api.Patterns.Reports;
using FitnessApp.Api.Patterns.Strategies;
using FitnessApp.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.Configure<AdminOptions>(builder.Configuration.GetSection(AdminOptions.SectionName));
builder.Services.AddSingleton<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddSingleton<WorkoutCreator, CardioWorkoutCreator>();
builder.Services.AddSingleton<WorkoutCreator, StrengthWorkoutCreator>();
builder.Services.AddSingleton<WorkoutCreator, YogaWorkoutCreator>();
builder.Services.AddSingleton<WorkoutCreatorResolver>();
builder.Services.AddScoped<IWorkoutService, WorkoutService>();
builder.Services.AddScoped<IExerciseService, ExerciseService>();
builder.Services.AddSingleton<TrainingProgramDirector>();
builder.Services.AddScoped<IProgramService, ProgramService>();
builder.Services.AddSingleton<ICalorieStrategy, PersonalCalorieStrategy>();
builder.Services.AddSingleton<ICalorieStrategy, WeightCalorieStrategy>();
builder.Services.AddSingleton<ICalorieStrategy, AverageCalorieStrategy>();
builder.Services.AddSingleton<CalorieCalculator>();
builder.Services.AddScoped<IActivityObserver, AchievementObserver>();
builder.Services.AddScoped<IActivityObserver, ChallengeObserver>();
builder.Services.AddScoped<ActivityPublisher>();
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddScoped<IWeightService, WeightService>();
builder.Services.AddScoped<IStatisticsService, StatisticsService>();
builder.Services.AddScoped<IAchievementService, AchievementService>();
builder.Services.AddScoped<ILeaderboardService, LeaderboardService>();
builder.Services.AddScoped<IChallengeService, ChallengeService>();
builder.Services.AddScoped<ProgressReportGenerator>();
builder.Services.AddScoped<PopularWorkoutsReportGenerator>();
builder.Services.AddScoped<ActivityReportGenerator>();
builder.Services.AddScoped<IReminderService, ReminderService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddOptions<ReminderOptions>()
    .Bind(builder.Configuration.GetSection(ReminderOptions.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddScoped<ReminderDispatcher>();
builder.Services.AddHostedService<ReminderWorker>();
builder.Services.AddScoped<AdminSeeder>();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<AppExceptionHandler>();
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false)));
builder.Services.AddOpenApi();

var app = builder.Build();

await using (var scope = app.Services.CreateAsyncScope())
{
    await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();
    await scope.ServiceProvider.GetRequiredService<AdminSeeder>().SeedAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
