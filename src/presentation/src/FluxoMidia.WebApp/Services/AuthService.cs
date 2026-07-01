using Microsoft.JSInterop;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;
using System.Linq;
using Microsoft.AspNetCore.Components.Authorization;

namespace FluxoMidia.WebApp.Services;

public class AuthService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IJSRuntime _jsRuntime;

    public event Action? OnAuthStateChanged;
    public string? Token { get; private set; }
    public ClaimsPrincipal Principal { get; private set; } = new ClaimsPrincipal(new ClaimsIdentity());

    public AuthService(IHttpClientFactory httpClientFactory, IJSRuntime jsRuntime)
    {
        _httpClientFactory = httpClientFactory;
        _jsRuntime = jsRuntime;
    }

    public async Task InitializeAsync()
    {
        var token = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "authToken");
        if (!string.IsNullOrEmpty(token))
        {
            await LoginFromTokenAsync(token);
        }
    }

    public async Task<string?> LoginAsync(string username, string password)
    {
        var authClient = _httpClientFactory.CreateClient("AuthApi");
        var response = await authClient.PostAsJsonAsync("/api/auth/login", new { username, password });

        if (!response.IsSuccessStatusCode)
        {
            return "Credenciais inválidas.";
        }

        var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
        await LoginFromTokenAsync(result?.Token);

        return null; // Indica sucesso
    }

    public async Task LoginFromTokenAsync(string? token)
    {
        if (string.IsNullOrEmpty(token))
        {
            return;
        }

        Token = token;
        Principal = ParseClaimsFromJwt(token);
        await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "authToken", token);

        NotifyAuthStateChanged();
    }

    public async Task LogoutAsync()
    {
        Token = null;
        Principal = new ClaimsPrincipal(new ClaimsIdentity());
        await _jsRuntime.InvokeVoidAsync("localStorage.removeItem", "authToken");
        NotifyAuthStateChanged();
    }

    private void NotifyAuthStateChanged() => OnAuthStateChanged?.Invoke();

    private class LoginResponse { public string Token { get; set; } = ""; }

    private static ClaimsPrincipal ParseClaimsFromJwt(string jwt)
    {
        var claims = new List<Claim>();
        var payload = jwt.Split('.')[1];
        var jsonBytes = ParseBase64WithoutPadding(payload);
        var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonBytes);

        if (keyValuePairs is not null)
        {
            if (keyValuePairs.TryGetValue("sub", out object? userId))
            {
                claims.Add(new Claim(ClaimTypes.NameIdentifier, userId.ToString()!));
            }

            if (keyValuePairs.TryGetValue("name", out object? username))
            {
                claims.Add(new Claim(ClaimTypes.Name, username.ToString()!));
            }

            if (keyValuePairs.TryGetValue("role", out object? role))
            {
                claims.Add(new Claim(ClaimTypes.Role, role.ToString()!));
            }
        }

        return new ClaimsPrincipal(new ClaimsIdentity(claims, "jwt"));
    }

    private static byte[] ParseBase64WithoutPadding(string base64)
    {
        switch (base64.Length % 4)
        {
            case 2: base64 += "=="; break;
            case 3: base64 += "="; break;
        }
        return Convert.FromBase64String(base64);
    }
}