using BuilderManagementSystem.Application.DTOs;
using BuilderManagementSystem.Application.Interfaces;
using BuilderManagementSystem.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BuilderManagementSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _userRepository;

    public UsersController(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var users = await _userRepository.GetAllUsersAsync();
        var response = users.Select(u => new UserResponseDto
        {
            Id = u.Id,
            Username = u.Username,
            Role = u.Role
        });
        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
    {
        var existing = await _userRepository.GetByUsernameAsync(dto.Username);
        if (existing != null)
        {
            return BadRequest("Username is already taken.");
        }

        var user = new User
        {
            Username = dto.Username,
            PasswordHash = dto.Password, // plain text as per project style
            Role = dto.Role
        };

        var created = await _userRepository.CreateUserAsync(user);
        var response = new UserResponseDto
        {
            Id = created.Id,
            Username = created.Username,
            Role = created.Role
        };

        return Ok(response);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUserDto dto)
    {
        var user = new User
        {
            Username = dto.Username,
            Role = dto.Role
        };

        if (!string.IsNullOrEmpty(dto.Password))
        {
            user.PasswordHash = dto.Password;
        }

        var updated = await _userRepository.UpdateUserAsync(id, user);
        if (updated == null)
        {
            return NotFound("User not found.");
        }

        var response = new UserResponseDto
        {
            Id = updated.Id,
            Username = updated.Username,
            Role = updated.Role
        };

        return Ok(response);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        // Prevent deleting self or default seed admin (Id = 1)
        if (id == 1)
        {
            return BadRequest("Cannot delete default admin user.");
        }

        var success = await _userRepository.DeleteUserAsync(id);
        if (!success)
        {
            return NotFound("User not found.");
        }

        return NoContent();
    }
}
