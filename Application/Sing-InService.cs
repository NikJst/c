using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Server.IIS;
using Microsoft.Extensions.Logging;

public class CookieSignInService
{
    private readonly IDbContextFactory<ApplicationDbContext> dbContextFactory;
    private readonly ILogger<CookieSignInService> logger;


    public CookieSignInService(IDbContextFactory<ApplicationDbContext> dbContextFactory, ILogger<CookieSignInService> logger)
    {
        this.dbContextFactory = dbContextFactory;
        this.logger = logger;
    }

    public async Task SignInUserAsync(HttpContext httpContext, Guid userId)
    {
        var dbcontext = dbContextFactory.CreateDbContext();

        var user = await dbcontext.Users.FindAsync(userId);

        if (user == null) throw new InvalidOperationException("Пользователь не найден");

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username!),
            new Claim(ClaimTypes.Role, user.Role!) // Обновленная роль из БД
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        //создаем новые куки..
        await httpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties 
            { 
                IsPersistent = true 
            });
            logger.LogWarning("Перезаписали куки, отдали клиенту ! ");
    }

    public async Task SignOutUserAsync(HttpContext httpContext)
    {
        System.Console.WriteLine("Signing out user");
        if (httpContext.User.Identity.IsAuthenticated)
        {
            await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme); //стиraем куку
            System.Console.WriteLine("Куки были стерты!");
        }
    }
}