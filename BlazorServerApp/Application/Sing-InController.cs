using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly CookieSignInService _signInService;
    ILogger<AuthController> logger;
    private readonly IDbContextFactory<ApplicationDbContext> dbContextFactory;

    public AuthController(CookieSignInService signInService,  ILogger<AuthController> logger, IDbContextFactory<ApplicationDbContext> dbContextFactory)
    {
        this.dbContextFactory = dbContextFactory;
        _signInService = signInService;
        this.logger = logger;

        
    }

    // [Authorize]
   [HttpPost("refresh-cookie")]

public async Task<IActionResult> RefreshCookie([FromBody] Guid userId){
        try
        {
            logger.LogInformation("зашли в контроллер RefreshCookie");
            await _signInService.SignInUserAsync(HttpContext, userId);
            return Ok();
        }
        catch (InvalidOperationException)
        {
            logger.LogInformation("пользователь не найден");
            return NotFound();
        }
        }
    
    // [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        logger.LogInformation("зашли в контроллер Logout");
        await _signInService.SignOutUserAsync(HttpContext);
        logger.LogInformation("вышли из контроллера Logout");
        return Ok(200);
    }
    [HttpPost("login")]
public async Task<IActionResult> Login([FromBody] Guid userId)
{
    var dbcontext = dbContextFactory.CreateDbContext();
    var user = await dbcontext.Users.FindAsync(userId); // получить пользователя

    var claims = new[]
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Username),
        new Claim(ClaimTypes.Role, user.Role)
    };

    var principal = new ClaimsPrincipal(
        new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));

    await HttpContext.SignInAsync(
        CookieAuthenticationDefaults.AuthenticationScheme,
        principal);
logger.LogWarning("User signed in successfully ! ");
    return Ok();
}
}