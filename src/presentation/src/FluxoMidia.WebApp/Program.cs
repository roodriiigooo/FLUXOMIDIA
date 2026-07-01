using FluxoMidia.WebApp;
using FluxoMidia.WebApp.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using System; // Adicionado para a classe Uri

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configuração dos HttpClients para nossas APIs de Backend
builder.Services.AddHttpClient("BffApi", client =>
    client.BaseAddress = new Uri("http://localhost:8081/"));

builder.Services.AddHttpClient("AuthApi", client =>
    client.BaseAddress = new Uri("http://localhost:8082/"));

// Registra o HttpClient para a API de Ingestão
builder.Services.AddHttpClient("IngestionApi", client =>
    client.BaseAddress = new Uri("http://localhost:8080/"));

// Configuração de Autenticação e Estado
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();
builder.Services.AddScoped<AuthService>();

// Registro de Serviços da Aplicação
builder.Services.AddScoped<ApiClient>();

// Constrói e executa a aplicação
var host = builder.Build();

var authService = host.Services.GetRequiredService<AuthService>();
await authService.InitializeAsync();

await host.RunAsync();