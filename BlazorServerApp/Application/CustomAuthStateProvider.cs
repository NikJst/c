using System.Security.Claims;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
//тут только отдаются claims для клиентов
public class CustomAuthStateProvider : AuthenticationStateProvider
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbContextFactory;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly PersistentComponentState _state;
    private readonly ILogger<CustomAuthStateProvider> _logger;

    private User? _currentUser;

    public CustomAuthStateProvider(IHttpContextAccessor httpContextAccessor, PersistentComponentState state, IDbContextFactory<ApplicationDbContext> dbContextFactory, ILogger<CustomAuthStateProvider> logger)
    {
        _httpContextAccessor = httpContextAccessor;
        _state = state;
        _dbContextFactory = dbContextFactory;
        _logger = logger;

        // Blazor вызовет метод PersistUser и «зашьет» данные в страницу
        _state.RegisterOnPersisting(PersistUser);
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var user = _httpContextAccessor.HttpContext?.User
                   ?? new ClaimsPrincipal(new ClaimsIdentity());

        _logger.LogInformation("Getting authentication state");
        return Task.FromResult(new AuthenticationState(user));
    }
    public async Task ClearUser()
    {
        // Создаем пустую личность (гость)
        var anonymous = new ClaimsPrincipal(new ClaimsIdentity());
        var authState = Task.FromResult(new AuthenticationState(anonymous));

        // Уведомляем систему, чтобы все AuthorizeView мгновенно перерисовались
        NotifyAuthenticationStateChanged(authState);
    }

    // Этот метод автоматически сработает в конце Этапа 1
    private Task PersistUser()
    {
        if (_currentUser is not null)
        {
            // Сохраняем объект пользователя в состояние страницы
            _state.PersistAsJson("IdentityData", _currentUser);
        }
        return Task.CompletedTask;

    }
}
