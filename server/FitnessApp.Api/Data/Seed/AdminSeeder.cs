using FitnessApp.Api.Models;
using FitnessApp.Api.Models.Enums;
using FitnessApp.Api.Options;
using FitnessApp.Api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FitnessApp.Api.Data.Seed;

public class AdminSeeder(
    AppDbContext context,
    IPasswordHasher<User> passwordHasher,
    IOptions<AdminOptions> options)
{
    public async Task SeedAsync()
    {
        var settings = options.Value;

        if (string.IsNullOrWhiteSpace(settings.Email) || string.IsNullOrWhiteSpace(settings.Password))
        {
            return;
        }

        if (await context.Users.AnyAsync(user => user.Role == UserRole.Admin))
        {
            return;
        }

        var admin = new User
        {
            Email = AuthService.NormalizeEmail(settings.Email),
            Name = "Адміністратор",
            PasswordHash = string.Empty,
            Role = UserRole.Admin
        };
        admin.PasswordHash = passwordHasher.HashPassword(admin, settings.Password);

        context.Users.Add(admin);
        await context.SaveChangesAsync();
    }
}
