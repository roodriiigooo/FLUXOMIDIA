using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Contracts;
using Shared.Infrastructure.Persistence.Postgres.Queries;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace FluxoMidia.Bff.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class JobsController : ControllerBase
{
    private readonly JobQueries _jobQueries;
    private readonly ILogger<JobsController> _logger;

    public JobsController(JobQueries jobQueries, ILogger<JobsController> logger)
    {
        _jobQueries = jobQueries;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<JobStatusDto>>> GetJobsForUser(
        [FromQuery] string? searchTerm = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 15)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdString, out var userId))
        {
            return Forbid();
        }

        var jobs = await _jobQueries.GetJobsByUserIdAsync(userId, searchTerm, pageNumber, pageSize);
        return Ok(jobs);
    }

    [HttpGet("by-asset/{mediaAssetId:guid}")]
    public async Task<IActionResult> GetJobStatusByMediaAssetId(Guid mediaAssetId)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdString, out var userId))
        {
            return Forbid();
        }

        var jobStatus = await _jobQueries.GetJobStatusByMediaAssetIdAsync(mediaAssetId);

        if (jobStatus is null)
        {
            return NotFound();
        }

        if (jobStatus.UserId != userId)
        {
            _logger.LogWarning("ACESSO NEGADO: Usuário {User} tentou acessar job do usuário {JobOwner}", userId, jobStatus.UserId);
            return Forbid();
        }

        return Ok(jobStatus);
    }
}