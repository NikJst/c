using System.Security.Claims;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Http;

public class CustomAuthStateProvider : AuthenticationStateProvider
{
    private readonly IUserService _userService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly PersistentComponentState _state;
    private readonly PersistingComponentStateSubscription _subscription;
    
    private User? _currentUser;

    public CustomAuthStateProvider(
        IUserService userService, 
        IHttpContextAccessor httpContextAccessor,
        PersistentComponentState state)
    {
        _userService = userService;
        _httpContextAccessor = httpContextAccessor;
        _state = state;

        // Регистрируем подписку: перед тем как отдать HTML браузеру, 
        // Blazor вызовет метод PersistUser и «зашьет» данные в страницу
        _subscription = _state.RegisterOnPersisting(PersistUser);
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        // 1. Пытаемся восстановить пользователя из сохраненного состояния (Этап 2 - Интерактивность)
        if (_state.TryTakeFromJson<User>("IdentityData", out var restoredUser))
        {
            _currentUser = restoredUser;
        }
        // 2. Если состояния еще нет, значит это Этап 1 (Пререндер) — читаем куки через HttpContext
        else
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext is not null)
            {
                // Ваш рабочий метод получения юзера по кукам
                _currentUser = await _userService.GetOrCreateUser(httpContext);
            }
        }

        // Если пользователя нет ни в куках, ни в сохраненном состоянии
        if (_currentUser == null)
        {
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        }

        // Собираем Claims для авторизации
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, _currentUser.Id.ToString()),
            new Claim(ClaimTypes.Name, _currentUser.Username)
        };

        var identity = new ClaimsIdentity(claims, "CookieAuth");
        return new AuthenticationState(new ClaimsPrincipal(identity));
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
