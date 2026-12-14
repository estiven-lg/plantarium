using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Plantarium.Modules.Auth.Application.DTOs;
using Plantarium.Modules.Auth.Application.Interfaces;

namespace Plantarium.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService auth) : ControllerBase
{
    [HttpPost("sign-up")]
    [AllowAnonymous]
    [Produces("application/json")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
    {
        var (result, errors) = await auth.RegisterAsync(request);
        if (result is null)
            return BadRequest(new { errors });

        return Ok(new { result });
    }

    [HttpPost("sign-in")]
    [AllowAnonymous]
    [Produces("application/json")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var result = await auth.LoginAsync(request);
        if (result is null)
            return Unauthorized();
        return Ok(result);
    }

    [HttpPost("sign-out")]
    [Authorize]
    [Produces("application/json")]
    public IActionResult Logout()
    {
        var jti = User.FindFirstValue("jti");
        var exp = User.FindFirstValue("exp");

        if (jti is not null && long.TryParse(exp, out var seconds))
            auth.Logout(jti, DateTimeOffset.FromUnixTimeSeconds(seconds));

        return NoContent();
    }

    [HttpGet("me")]
    [Authorize]
    [Produces("application/json")]
    public ActionResult<UserDto> Me() =>
        Ok(
            new
            {
                id = User.FindFirstValue("sub"),
                username = User.FindFirstValue("name"),
                email = User.FindFirstValue("email"),
                roles = User.FindAll("role").Select(c => c.Value),
            }
        );
}
