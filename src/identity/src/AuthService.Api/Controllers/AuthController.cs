using AuthService.Api.Services;
using AuthService.Domain;
using AuthService.Domain.Ports;
using Microsoft.AspNetCore.Mvc;
using Shared.Contracts;
using System;
using System.Threading.Tasks;

namespace AuthService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly IUserRepository _userRepository;

    public AuthController(TokenService tokenService, IUserRepository userRepository)
    {
        _tokenService = tokenService;
        _userRepository = userRepository;
    }

    public record RegisterRequest(string Username, string Password);

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var existingUser = await _userRepository.GetByUsernameAsync(request.Username);

        if (existingUser is not null)
        {
            return Conflict("Username already exists.");
        }

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        var user = new User(request.Username, passwordHash, UserRoles.User);

        //user.AddCredits(50); // Inicia com creditos via API

        await _userRepository.AddAsync(user);

        return Ok(new { message = "User registered successfully.", userId = user.Id });
    }

    [HttpPost("register-admin")]
    public async Task<IActionResult> RegisterAdmin([FromBody] RegisterRequest request)
    {
        var existingUser = await _userRepository.GetByUsernameAsync(request.Username);
        if (existingUser is not null)
            return Conflict("Username already exists.");

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        var user = new User(request.Username, passwordHash, UserRoles.Admin);

        //user.AddCredits(50); // Inicia com creditos via API

        await _userRepository.AddAsync(user);

        return Ok(new { message = "Admin user registered successfully.", userId = user.Id });
    }

    public record LoginRequest(string Username, string Password);
    public record LoginResponse(string Token);
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _userRepository.GetByUsernameAsync(request.Username);

        if (user == null)
        {
            return Unauthorized("Invalid credentials.");
        }

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return Unauthorized("Invalid credentials.");
        }

        var token = _tokenService.GenerateToken(user);
        return Ok(new LoginResponse(token));
    }
}