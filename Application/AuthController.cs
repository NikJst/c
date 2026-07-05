using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly CookieSignInService _signInService;

    public AuthController(CookieSignInService signInService)
    {
        _signInService = signInService;
    }

    [Authorize]
    [HttpPost("refresh-cookie")]
    public async Task<IActionResult> RefreshCookie()
    {
        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        
        if (!Guid.TryParse(userIdStr, out var userId))
        {
            return BadRequest();
        }

        try
        {
            await _signInService.SignInUserAsync(HttpContext, userId);
            return Ok();
        }
        catch (InvalidOperationException)
        {
            return NotFound();
        }
    }
    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _signInService.SignOutUserAsync(HttpContext);
        return Ok();
    }
}