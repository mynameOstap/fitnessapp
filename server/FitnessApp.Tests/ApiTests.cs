using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace FitnessApp.Tests;

public sealed class ApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly string[] PrivatePaths =
        ["profile", "programs", "sessions", "achievements", "reminders", "reports/progress"];

    private static CancellationToken Token => CancellationToken.None;

    [Fact]
    public async Task PrivateEndpoints_RequireLogin()
    {
        var client = factory.CreateClient();

        foreach (var path in PrivatePaths)
        {
            var response = await client.GetAsync($"/api/{path}", Token);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }

    [Fact]
    public async Task Register_RejectsDuplicateEmail()
    {
        var client = factory.CreateClient();
        var body = new { email = "same@fit.test", password = "password-1", name = "Олена" };

        var first = await client.PostAsJsonAsync("/api/auth/register", body, Token);
        var second = await client.PostAsJsonAsync("/api/auth/register", body, Token);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task AdminEndpoints_RejectRegularUser()
    {
        var client = await CreateUserClientAsync("regular@fit.test");

        var response = await client.GetAsync("/api/users", Token);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Program_IsHiddenFromOtherUsers()
    {
        var owner = await CreateUserClientAsync("owner@fit.test");
        var stranger = await CreateUserClientAsync("stranger@fit.test");
        var created = await owner.PostAsJsonAsync(
            "/api/programs/generate",
            new { goal = "WeightLoss", difficulty = "Beginner", daysPerWeek = 3, durationWeeks = 4 },
            Token);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        Assert.Equal(HttpStatusCode.OK, (await owner.GetAsync(created.Headers.Location, Token)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await stranger.GetAsync(created.Headers.Location, Token)).StatusCode);
    }

    [Fact]
    public async Task Session_GrantsFirstAchievement()
    {
        var client = await CreateUserClientAsync("athlete@fit.test");

        var response = await client.PostAsJsonAsync(
            "/api/sessions",
            new { workoutId = 1, durationMinutes = 20, exercisesCompleted = 2 },
            Token);
        var achievements = await client.GetFromJsonAsync<JsonElement>("/api/achievements", Token);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(
            ["Перший крок"],
            achievements.EnumerateArray()
                .Where(item => item.GetProperty("earnedAt").ValueKind != JsonValueKind.Null)
                .Select(item => item.GetProperty("title").GetString()));
    }

    private async Task<HttpClient> CreateUserClientAsync(string email)
    {
        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync(
            "/api/auth/register",
            new { email, password = "password-1", name = "Олена" },
            Token);
        var session = await response.Content.ReadFromJsonAsync<JsonElement>(Token);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", session.GetProperty("token").GetString());

        return client;
    }
}
