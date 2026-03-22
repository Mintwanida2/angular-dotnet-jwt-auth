using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RegisterAPI.Models;
using RegisterAPI.Services;

namespace RegisterAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IJwtService _jwtService;

    public AuthController(IAuthService authService, IJwtService jwtService)
    {
        _authService = authService;
        _jwtService = jwtService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (success, message, user) = await _authService.RegisterAsync(dto);
        if (!success)
            return BadRequest(new { message });

        return Ok(new { message });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (success, message, user) = await _authService.LoginAsync(dto);
        if (!success)
            return Unauthorized(new { message });

        var token = _jwtService.GenerateToken(user!);
        var expiresAt = _jwtService.GetExpiration();

        return Ok(new AuthResponseDto
        {
            Token = token,
            Username = user!.Username,
            ExpiresAt = expiresAt
        });
    }

    [Authorize]
    [HttpGet("profile")]
    public IActionResult Profile()
    {
        var username = User.Identity?.Name;
        return Ok(new { username, message = "Welcome!" });
    }
}