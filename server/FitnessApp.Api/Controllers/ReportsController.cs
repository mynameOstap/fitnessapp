using FitnessApp.Api.Contracts;
using FitnessApp.Api.Extensions;
using FitnessApp.Api.Models.Enums;
using FitnessApp.Api.Patterns.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessApp.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/reports")]
public class ReportsController(
    ProgressReportGenerator progressReport,
    PopularWorkoutsReportGenerator popularWorkoutsReport,
    ActivityReportGenerator activityReport) : ControllerBase
{
    [HttpGet("progress")]
    public async Task<ActionResult<ReportResponse<ProgressReportRow>>> GetProgress(
        [FromQuery] PeriodFilter period,
        CancellationToken cancellationToken)
    {
        return Ok(await progressReport.GenerateAsync(User.GetUserId(), period, cancellationToken));
    }

    [HttpGet("popular-workouts")]
    public async Task<ActionResult<ReportResponse<PopularWorkoutRow>>> GetPopularWorkouts(
        [FromQuery] PeriodFilter period,
        CancellationToken cancellationToken)
    {
        return Ok(await popularWorkoutsReport.GenerateAsync(User.GetUserId(), period, cancellationToken));
    }

    [HttpGet("activity")]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<ActionResult<ReportResponse<ActivityReportRow>>> GetActivity(
        [FromQuery] PeriodFilter period,
        CancellationToken cancellationToken)
    {
        return Ok(await activityReport.GenerateAsync(User.GetUserId(), period, cancellationToken));
    }
}
