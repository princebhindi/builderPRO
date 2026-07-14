using BuilderManagementSystem.Application.DTOs;
using BuilderManagementSystem.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BuilderManagementSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;

    public AuthController(IUserRepository userRepository, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        var user = await _userRepository.GetByUsernameAsync(request.Username);
        
        // Note: We are using a plain text password match here for simplicity 
        // since we haven't implemented a password hashing mechanism yet.
        if (user == null || user.PasswordHash != request.Password)
        {
            return Unauthorized("Invalid username or password.");
        }

        var token = _tokenService.GenerateToken(user);

        return Ok(new LoginResponseDto
        {
            Username = user.Username,
            Token = token,
            Role = user.Role
        });
    }
}
