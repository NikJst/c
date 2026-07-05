using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

public class CookieSignInService
{
    private readonly IDbContextFactory<ApplicationDbContext> dbContextFactory;


    public CookieSignInService(IDbContextFactory<ApplicationDbContext> dbContextFactory )
    {
        this.dbContextFactory = dbContextFactory;
    }

    public async Task SignInUserAsync(HttpContext httpContext, Guid userId)
    {
        var user = await dbContextFactory.CreateDbContext().Users.FindAsync(userId);
        if (user == null) throw new InvalidOperationException("Пользователь не найден");

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role) // Обновленная роль из БД
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await httpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = true });
    }
    public async Task SignOutUserAsync(HttpContext httpContext)
    {
        await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme); //сттраем куку
    }
}