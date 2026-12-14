using FitnessApp.Api.Contracts;
using FitnessApp.Api.Data;
using FitnessApp.Api.Exceptions;
using FitnessApp.Api.Extensions;
using FitnessApp.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessApp.Api.Services;

public class WeightService(AppDbContext context) : IWeightService
{
    public async Task<IReadOnlyList<WeightResponse>> GetAllAsync(
        int userId,
        PeriodFilter period,
        CancellationToken cancellationToken)
    {
        return await context.WeightEntries
            .Where(entry => entry.UserId == userId)
            .InPeriod(period)
            .OrderBy(entry => entry.Date)
            .Select(entry => new WeightResponse(entry.Date, entry.WeightKg))
            .ToListAsync(cancellationToken);
    }

    public async Task<WeightResponse> SaveAsync(
        int userId,
        SaveWeightRequest request,
        CancellationToken cancellationToken)
    {
        var date = request.Date!.Value;
        var entry = await context.WeightEntries
            .SingleOrDefaultAsync(item => item.UserId == userId && item.Date == date, cancellationToken);

        if (entry is null)
        {
            entry = new WeightEntry { UserId = userId, Date = date };
            context.WeightEntries.Add(entry);
        }

        entry.WeightKg = request.WeightKg;

        var hasNewerEntry = await context.WeightEntries
            .AnyAsync(item => item.UserId == userId && item.Date > date, cancellationToken);

        if (!hasNewerEntry)
        {
            var user = await FindUserAsync(userId, cancellationToken);
            user.WeightKg = request.WeightKg;
        }

        await context.SaveChangesAsync(cancellationToken);

        return new WeightResponse(date, request.WeightKg);
    }

    public async Task DeleteAsync(int userId, DateOnly date, CancellationToken cancellationToken)
    {
        var entry = await context.WeightEntries
            .SingleOrDefaultAsync(item => item.UserId == userId && item.Date == date, cancellationToken)
            ?? throw new NotFoundException("Запис про вагу не знайдено.");
        var latest = await context.WeightEntries
            .Where(item => item.UserId == userId && item.Date != date)
            .OrderByDescending(item => item.Date)
            .FirstOrDefaultAsync(cancellationToken);

        if (latest is null || latest.Date < date)
        {
            var user = await FindUserAsync(userId, cancellationToken);
            user.WeightKg = latest?.WeightKg;
        }

        context.WeightEntries.Remove(entry);
        await context.SaveChangesAsync(cancellationToken);
    }

    private async Task<User> FindUserAsync(int userId, CancellationToken cancellationToken)
    {
        return await context.Users.SingleOrDefaultAsync(item => item.Id == userId, cancellationToken)
            ?? throw new NotFoundException("Користувача не знайдено.");
    }
}
