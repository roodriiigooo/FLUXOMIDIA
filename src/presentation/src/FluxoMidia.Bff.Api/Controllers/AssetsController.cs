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
public class AssetsController : ControllerBase
{
    private readonly AssetQueries _assetQueries;

    public AssetsController(AssetQueries assetQueries)
    {
        _assetQueries = assetQueries;
    }

    [HttpGet("my-assets")]
    public async Task<ActionResult<PagedResult<AssetDto>>> GetMyAssets(
        [FromQuery] string? searchTerm = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 15)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdString, out var userId))
        {
            return Forbid();
        }

        var assets = await _assetQueries.GetAssetsByUserIdAsync(userId, searchTerm, pageNumber, pageSize);
        return Ok(assets);
    }
}