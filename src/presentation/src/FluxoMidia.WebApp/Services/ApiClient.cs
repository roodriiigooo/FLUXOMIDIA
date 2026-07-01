using Microsoft.Extensions.Logging;
using Shared.Contracts;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace FluxoMidia.WebApp.Services;

public class ApiClient
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly AuthService _authService;
    private readonly ILogger<ApiClient> _logger;

    public ApiClient(IHttpClientFactory httpClientFactory, AuthService authService, ILogger<ApiClient> logger)
    {
        _httpClientFactory = httpClientFactory;
        _authService = authService;
        _logger = logger;
    }

    private HttpClient CreateAuthenticatedClient(string apiName = "BffApi")
    {
        var client = _httpClientFactory.CreateClient(apiName);
        if (!string.IsNullOrEmpty(_authService.Token))
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _authService.Token);
        }
        return client;
    }

    public async Task NotifyUploadAsync(string fileName, string storagePath, List<string> desiredChannels)
    {
        var client = CreateAuthenticatedClient("IngestionApi");
        var response = await client.PostAsJsonAsync("/api/upload/notify", new { fileName, storagePath, desiredChannels });
        response.EnsureSuccessStatusCode();
    }

    // --- Métodos de Usuário Comum ---
    public async Task<PagedResult<JobStatusDto>?> GetMyJobsAsync(string? searchTerm = null, int pageNumber = 1, int pageSize = 15)
    {
        var client = CreateAuthenticatedClient();
        try
        {
            var url = $"/api/jobs?searchTerm={Uri.EscapeDataString(searchTerm ?? "")}&pageNumber={pageNumber}&pageSize={pageSize}";
            return await client.GetFromJsonAsync<PagedResult<JobStatusDto>>(url);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar 'Meus Jobs'");
            return new PagedResult<JobStatusDto>();
        }
    }

    public async Task<PagedResult<AssetDto>?> GetMyAssetsAsync(string? searchTerm = null, int pageNumber = 1, int pageSize = 15)
    {
        var client = CreateAuthenticatedClient();
        try
        {
            var url = $"/api/assets/my-assets?searchTerm={Uri.EscapeDataString(searchTerm ?? "")}&pageNumber={pageNumber}&pageSize={pageSize}";
            return await client.GetFromJsonAsync<PagedResult<AssetDto>>(url);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar 'Meus Assets'");
            return new PagedResult<AssetDto>();
        }
    }

    // --- Métodos de Admin (Usuários) ---
    public async Task<PagedResult<UserDto>?> GetUsersAsync(string? searchTerm = null, string? role = null, int pageNumber = 1, int pageSize = 15)
    {
        var client = CreateAuthenticatedClient();
        try
        {
            var searchTermQuery = $"searchTerm={Uri.EscapeDataString(searchTerm ?? string.Empty)}";
            var roleQuery = $"role={Uri.EscapeDataString(role ?? string.Empty)}";
            var pageQuery = $"pageNumber={pageNumber}";
            var pageSizeQuery = $"pageSize={pageSize}";
            var url = $"/api/admin/users?{searchTermQuery}&{roleQuery}&{pageQuery}&{pageSizeQuery}";

            return await client.GetFromJsonAsync<PagedResult<UserDto>>(url);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar usuários");
            return new PagedResult<UserDto>();
        }
    }

    public async Task CreateUserAsync(string username, string password, string role)
    {
        var client = CreateAuthenticatedClient();
        var response = await client.PostAsJsonAsync("/api/admin/users", new { username, password, role });
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateUserPasswordAsync(Guid userId, string newPassword)
    {
        var client = CreateAuthenticatedClient();
        var response = await client.PutAsJsonAsync($"/api/admin/users/{userId}/password", new { newPassword });
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateUserRoleAsync(Guid userId, string newRole)
    {
        var client = CreateAuthenticatedClient();
        var response = await client.PutAsJsonAsync($"/api/admin/users/{userId}/role", new { newRole });
        response.EnsureSuccessStatusCode();
    }

    // --- Métodos de Admin (Assets e Jobs) ---
    public async Task<PagedResult<AssetDto>?> GetAssetsAdminAsync(string? searchTerm = null, int pageNumber = 1, int pageSize = 15)
    {
        var client = CreateAuthenticatedClient();
        try
        {
            var url = $"/api/admin/assets?searchTerm={Uri.EscapeDataString(searchTerm ?? "")}&pageNumber={pageNumber}&pageSize={pageSize}";
            return await client.GetFromJsonAsync<PagedResult<AssetDto>>(url);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar 'Todos os Assets'");
            return new PagedResult<AssetDto>();
        }
    }

    public async Task<PagedResult<JobStatusDto>?> GetAllJobsAdminAsync(string? searchTerm = null, int pageNumber = 1, int pageSize = 15)
    {
        var client = CreateAuthenticatedClient();
        try
        {
            var url = $"/api/admin/jobs?searchTerm={Uri.EscapeDataString(searchTerm ?? "")}&pageNumber={pageNumber}&pageSize={pageSize}";
            return await client.GetFromJsonAsync<PagedResult<JobStatusDto>>(url);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar 'Todos os Jobs'");
            return new PagedResult<JobStatusDto>();
        }
    }

    public async Task<PagedResult<VoucherDto>?> GetVouchersAsync(int pageNumber = 1, int pageSize = 15, string? searchTerm = null, bool? isStock = null)
    {
        var client = CreateAuthenticatedClient();
        try
        {
            var query = $"pageNumber={pageNumber}&pageSize={pageSize}&searchTerm={Uri.EscapeDataString(searchTerm ?? "")}&isStock={isStock}";
            var url = $"/api/admin/vouchers?{query}";
            return await client.GetFromJsonAsync<PagedResult<VoucherDto>>(url);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar vouchers");
            return new PagedResult<VoucherDto>();
        }
    }

    public async Task<VoucherDto?> GenerateVoucherAsync(int amount, DateTime? expiresAt)
    {
        var client = CreateAuthenticatedClient();
        var response = await client.PostAsJsonAsync("/api/admin/vouchers", new { amount, expiresAt });
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<VoucherDto>();
    }

    public async Task<VoucherDto?> AssignVoucherAsync(string code, string username)
    {
        var client = CreateAuthenticatedClient();
        var response = await client.PostAsJsonAsync($"/api/admin/vouchers/{code}/assign", new { username });
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<VoucherDto>();
    }
}