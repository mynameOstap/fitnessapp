using FitnessApp.Api.Contracts;
using FitnessApp.Api.Data;
using FitnessApp.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Api.Services;

public class ProfileService(AppDbContext context) : IProfileService
{
    public async Task<ProfileResponse?> GetAsync(int userId, CancellationToken cancellationToken)
    {
        var user = await context.Users.AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == userId, cancellationToken);

        return user is null ? null : ToResponse(user);
    }

    public async Task<ProfileResponse?> UpdateAsync(
        int userId,
        UpdateProfileRequest request,
        CancellationToken cancellationToken)
    {
        var user = await context.Users.SingleOrDefaultAsync(item => item.Id == userId, cancellationToken);

        if (user is null)
        {
            return null;
        }

        if (request.WeightKg is { } weight && weight != user.WeightKg)
        {
            await SaveWeightEntryAsync(userId, weight, cancellationToken);
        }

        user.Name = request.Name.Trim();
        user.Gender = request.Gender;
        user.BirthDate = request.BirthDate;
        user.WeightKg = request.WeightKg;
        user.HeightCm = request.HeightCm;

        await context.SaveChangesAsync(cancellationToken);

        return ToResponse(user);
    }

    public async Task<IReadOnlyList<UserSummaryResponse>> GetUsersAsync(CancellationToken cancellationToken)
    {
        return await context.Users
            .OrderBy(user => user.Id)
            .Select(user => new UserSummaryResponse(user.Id, user.Email, user.Name, user.Role, user.CreatedAt))
            .ToListAsync(cancellationToken);
    }

    private async Task SaveWeightEntryAsync(int userId, double weight, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var entry = await context.WeightEntries
            .SingleOrDefaultAsync(item => item.UserId == userId && item.Date == today, cancellationToken);

        if (entry is null)
        {
            context.WeightEntries.Add(new WeightEntry { UserId = userId, Date = today, WeightKg = weight });
        }
        else
        {
            entry.WeightKg = weight;
        }
    }

    private static ProfileResponse ToResponse(User user)
    {
        return new ProfileResponse(
            user.Id,
            user.Email,
            user.Name,
            user.Role,
            user.Gender,
            user.BirthDate,
            CalculateAge(user.BirthDate),
            user.WeightKg,
            user.HeightCm);
    }

    private static int? CalculateAge(DateOnly? birthDate)
    {
        if (birthDate is not { } date)
        {
            return null;
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        var age = today.Year - date.Year;

        return date.AddYears(age) > today ? age - 1 : age;
    }
}
