using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Contracts;
using Shared.Infrastructure.Persistence.Postgres.Queries;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace FluxoMidia.Bff.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly AdminQueries _adminQueries;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<AdminController> _logger;

    public AdminController(AdminQueries adminQueries, IHttpClientFactory httpClientFactory, ILogger<AdminController> logger)
    {
        _adminQueries = adminQueries;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    [HttpGet("assets")]
    public async Task<ActionResult<PagedResult<AssetDto>>> GetAllAssets(
        [FromQuery] string? searchTerm = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 15)
    {
        var assets = await _adminQueries.GetAllAssetsAsync(searchTerm, pageNumber, pageSize);
        return Ok(assets);
    }

    [HttpGet("jobs")]
    public async Task<ActionResult<PagedResult<JobStatusDto>>> GetAllJobs(
        [FromQuery] string? searchTerm = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 15)
    {
        var jobs = await _adminQueries.GetAllJobsAsync(searchTerm, pageNumber, pageSize);
        return Ok(jobs);
    }

    [HttpGet("vouchers")]
    public async Task<IActionResult> GetAllVouchers(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 15,
        [FromQuery] string? searchTerm = null,
        [FromQuery] bool? isStock = null)
    {
        _logger.LogInformation("BFF: Repassando requisição para GetAllVouchers no AuthService.");
        var authClient = CreateAuthServiceClient();
        var query = $"pageNumber={pageNumber}&pageSize={pageSize}&searchTerm={Uri.EscapeDataString(searchTerm ?? "")}&isStock={isStock}";

        var response = await authClient.GetAsync($"api/admin/vouchers?{query}");
        if (!response.IsSuccessStatusCode) return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());

        return Ok(await response.Content.ReadFromJsonAsync<object>());
    }

    public record GenerateVoucherRequest(int Amount, DateTime? ExpiresAt);
    [HttpPost("vouchers")]
    public async Task<IActionResult> GenerateVoucher([FromBody] GenerateVoucherRequest request)
    {
        _logger.LogInformation("BFF: Repassando requisição para GenerateVoucher no AuthService.");
        var authClient = CreateAuthServiceClient();
        var response = await authClient.PostAsJsonAsync("api/admin/vouchers", request);
        if (!response.IsSuccessStatusCode) return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());
        return Ok(await response.Content.ReadFromJsonAsync<object>());
    }

    public record AssignVoucherRequest(string Username);
    [HttpPost("vouchers/{code}/assign")]
    public async Task<IActionResult> AssignVoucher(string code, [FromBody] AssignVoucherRequest request)
    {
        _logger.LogInformation("BFF: Repassando requisição para AssignVoucher no AuthService.");
        var authClient = CreateAuthServiceClient();
        var response = await authClient.PostAsJsonAsync($"api/admin/vouchers/{code}/assign", request);
        if (!response.IsSuccessStatusCode) return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());
        return Ok(await response.Content.ReadFromJsonAsync<object>());
    }

    [HttpGet("users")]
    public async Task<ActionResult<PagedResult<UserDto>>> GetAllUsers(
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? role = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 15)
    {
        _logger.LogInformation("BFF: Repassando requisição para GetAllUsers no AuthService.");
        var authClient = CreateAuthServiceClient();

        var searchTermQuery = $"searchTerm={Uri.EscapeDataString(searchTerm ?? string.Empty)}";
        var roleQuery = $"role={Uri.EscapeDataString(role ?? string.Empty)}";
        var pageQuery = $"pageNumber={pageNumber}";
        var pageSizeQuery = $"pageSize={pageSize}";

        var response = await authClient.GetAsync($"api/admin/users?{searchTermQuery}&{roleQuery}&{pageQuery}&{pageSizeQuery}");

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("BFF: Chamada para AuthService em 'api/admin/users' falhou com status {StatusCode}", response.StatusCode);
            return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());
        }

        var users = await response.Content.ReadFromJsonAsync<PagedResult<UserDto>>();
        return Ok(users);
    }

    public record CreateUserRequest(string Username, string Password, string Role);
    [HttpPost("users")]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
    {
        _logger.LogInformation("BFF: Repassando requisição para CreateUser no AuthService.");
        var authClient = CreateAuthServiceClient();
        var response = await authClient.PostAsJsonAsync("api/admin/users", request);
        if (!response.IsSuccessStatusCode) return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());
        return Ok(await response.Content.ReadFromJsonAsync<object>());
    }

    public record UpdatePasswordRequest(string NewPassword);
    [HttpPut("users/{id:guid}/password")]
    public async Task<IActionResult> UpdatePassword(Guid id, [FromBody] UpdatePasswordRequest request)
    {
        _logger.LogInformation("BFF: Repassando requisição para UpdatePassword no AuthService.");
        var authClient = CreateAuthServiceClient();
        var response = await authClient.PutAsJsonAsync($"api/admin/users/{id}/password", request);
        if (!response.IsSuccessStatusCode) return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());
        return NoContent();
    }

    public record UpdateRoleRequest(string NewRole);
    [HttpPut("users/{id:guid}/role")]
    public async Task<IActionResult> UpdateRole(Guid id, [FromBody] UpdateRoleRequest request)
    {
        _logger.LogInformation("BFF: Repassando requisição para UpdateRole no AuthService.");
        var authClient = CreateAuthServiceClient();
        var response = await authClient.PutAsJsonAsync($"api/admin/users/{id}/role", request);
        if (!response.IsSuccessStatusCode) return StatusCode((int)response.StatusCode, await response.Content.ReadAsStringAsync());
        return NoContent();
    }

    private HttpClient CreateAuthServiceClient()
    {
        var client = _httpClientFactory.CreateClient("AuthApi");
        if (Request.Headers.TryGetValue("Authorization", out var authHeader))
        {
            client.DefaultRequestHeaders.Authorization = AuthenticationHeaderValue.Parse(authHeader);
        }
        return client;
    }
}