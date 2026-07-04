using System.Security.Claims;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Http;

public class CustomAuthStateProvider : AuthenticationStateProvider
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbContextFactory;
    private readonly IUserService _userService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly PersistentComponentState _state;

    
    private User? _currentUser;

    public CustomAuthStateProvider(IUserService userService,IHttpContextAccessor httpContextAccessor,PersistentComponentState state, IDbContextFactory<ApplicationDbContext> dbContextFactory)
    {
        _userService = userService;
        _httpContextAccessor = httpContextAccessor;
        _state = state;
        _dbContextFactory = dbContextFactory;

        // Blazor вызовет метод PersistUser и «зашьет» данные в страницу
        _state.RegisterOnPersisting(PersistUser);
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var dbcontext = await _dbContextFactory.CreateDbContextAsync();

        // При запуске пытаемся восстановить пользователя из сохраненного состояния (Этап 2 - Интерактивность)
        if (_state.TryTakeFromJson<User>("IdentityData", out var restoredUser))
        {
            _currentUser = restoredUser;
        }
        // 2. Если состояния еще нет, значит это Этап 1 (Пререндер) 
        else
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext is not null)
            {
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
            new Claim(ClaimTypes.Name, _currentUser.Username!),
            // new Claim(ClaimTypes.Role, _currentUser?.Role)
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
