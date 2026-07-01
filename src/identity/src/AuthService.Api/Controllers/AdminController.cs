using AuthService.Domain;
using AuthService.Domain.Ports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Contracts;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace AuthService.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = UserRoles.Admin)]
public class AdminController : ControllerBase
{
    private readonly IUserRepository _userRepository;

    public AdminController(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    [HttpGet("users")]
    public async Task<ActionResult<PagedResult<UserDto>>> GetAllUsers(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 15,
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? role = null)
    {
        var pagedResult = await _userRepository.GetAllAsync(pageNumber, pageSize, searchTerm, role);

        var userDtos = pagedResult.Items.Select(u => new UserDto
        {
            Id = u.Id,
            Username = u.Username,
            Role = u.Role,
            CreatedAt = u.CreatedAt
        }).ToList();

        var pagedUserDtos = new PagedResult<UserDto>
        {
            Items = userDtos,
            TotalCount = pagedResult.TotalCount,
            PageNumber = pagedResult.PageNumber,
            PageSize = pagedResult.PageSize
        };

        return Ok(pagedUserDtos);
    }

    public record CreateUserRequest(string Username, string Password, string Role);

    [HttpPost("users")]
    public async Task<IActionResult> CreateUser([FromBody] CreateUserRequest request)
    {
        var existingUser = await _userRepository.GetByUsernameAsync(request.Username);
        if (existingUser is not null) return Conflict("Username already exists.");

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        var newUser = new User(request.Username, passwordHash, request.Role);

        // --- A LINHA QUE FALTAVA ESTÁ AQUI ---
        newUser.AddCredits(50);
        // ------------------------------------

        await _userRepository.AddAsync(newUser);

        var userDto = new UserDto
        {
            Id = newUser.Id,
            Username = newUser.Username,
            Role = newUser.Role,
            CreatedAt = newUser.CreatedAt
        };
        return CreatedAtAction(nameof(GetAllUsers), new { id = newUser.Id }, userDto);
    }

    public record UpdatePasswordRequest(string NewPassword);

    [HttpPut("users/{id:guid}/password")]
    public async Task<IActionResult> UpdatePassword(Guid id, [FromBody] UpdatePasswordRequest request)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user is null) return NotFound();
        var newPasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        user.UpdatePassword(newPasswordHash);
        await _userRepository.UpdateAsync(user);
        return NoContent();
    }

    public record UpdateRoleRequest(string NewRole);

    [HttpPut("users/{id:guid}/role")]
    public async Task<IActionResult> UpdateRole(Guid id, [FromBody] UpdateRoleRequest request)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user is null) return NotFound();
        user.UpdateRole(request.NewRole);
        await _userRepository.UpdateAsync(user);
        return NoContent();
    }
}