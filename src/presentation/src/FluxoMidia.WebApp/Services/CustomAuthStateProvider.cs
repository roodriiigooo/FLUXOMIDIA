using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;
using System.Threading.Tasks;
using System;

namespace FluxoMidia.WebApp.Services;

public class CustomAuthStateProvider : AuthenticationStateProvider, IDisposable
{
    private readonly AuthService _authService;

    public CustomAuthStateProvider(AuthService authService)
    {
        _authService = authService;
        _authService.OnAuthStateChanged += NotifyAuthStateChanged;
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var principal = _authService.Principal;
        return Task.FromResult(new AuthenticationState(principal));
    }

    private void NotifyAuthStateChanged()
    {
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public void Dispose() => _authService.OnAuthStateChanged -= NotifyAuthStateChanged;
}