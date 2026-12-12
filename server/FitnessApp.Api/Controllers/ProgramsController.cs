using FitnessApp.Api.Contracts;
using FitnessApp.Api.Extensions;
using FitnessApp.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessApp.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/programs")]
public class ProgramsController(IProgramService programService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProgramResponse>>> GetAll(CancellationToken cancellationToken)
    {
        return Ok(await programService.GetAllAsync(User.GetUserId(), cancellationToken));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProgramResponse>> Get(int id, CancellationToken cancellationToken)
    {
        return Ok(await programService.GetAsync(User.GetUserId(), id, cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<ProgramResponse>> Create(
        SaveProgramRequest request,
        CancellationToken cancellationToken)
    {
        var program = await programService.CreateAsync(User.GetUserId(), request, cancellationToken);

        return CreatedAtAction(nameof(Get), new { id = program.Id }, program);
    }

    [HttpPost("generate")]
    public async Task<ActionResult<ProgramResponse>> Generate(
        GenerateProgramRequest request,
        CancellationToken cancellationToken)
    {
        var program = await programService.GenerateAsync(User.GetUserId(), request, cancellationToken);

        return CreatedAtAction(nameof(Get), new { id = program.Id }, program);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProgramResponse>> Update(
        int id,
        SaveProgramRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await programService.UpdateAsync(User.GetUserId(), id, request, cancellationToken));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await programService.DeleteAsync(User.GetUserId(), id, cancellationToken);

        return NoContent();
    }
}
