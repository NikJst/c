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
    private readonly IUserService _userService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly PersistentComponentState _state;
    private readonly ILogger<CustomAuthStateProvider> _logger;

    private User? _currentUser;

    public CustomAuthStateProvider(IUserService userService,IHttpContextAccessor httpContextAccessor,PersistentComponentState state, IDbContextFactory<ApplicationDbContext> dbContextFactory, ILogger<CustomAuthStateProvider> logger)
    {
        _userService = userService;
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

    // public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    // {
    //     var dbcontext = await _dbContextFactory.CreateDbContextAsync();

    //     // При запуске пытаемся восстановить пользователя из сохраненного состояния (Этап 2 - Интерактивность)
    //     if (_state.TryTakeFromJson<User>("IdentityData", out var restoredUser))
    //     {
    //         _logger.LogWarning("Зашли взять данные состояния из восстанвленного пользователя");
    //         _currentUser = restoredUser;
    //     }
    // }
        // 2. Если состояния еще нет, значит это Этап 1 (Пререндер) 
        // else
        // {
        //     //создадим гостя
        //     // var httpContext = _httpContextAccessor.HttpContext;
        //     // if (httpContext is not null)
        //     // {
        //         _currentUser = await _userService.CreateUser();
            
            
        // }

        // Если пользователя нет ни в куках, ни в сохраненном состоянии
        // if (_currentUser == null)
        // {
        //     return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        // }
//         try 
//         {
//             var claims = new List<Claim>
//             {
//                 new Claim(ClaimTypes.NameIdentifier, _currentUser.Id.ToString()),
//                 new Claim(ClaimTypes.Name, _currentUser.Username ?? string.Empty),
//                 new Claim(ClaimTypes.Role, _currentUser.Role ?? "Guest")
//             };
//         _logger.LogInformation("Создание claims для аутентифицированного пользователя");
//         var identity = new ClaimsIdentity(claims, "CookieAuth");
//         var principal = new ClaimsPrincipal(identity);
        
//             foreach (var claim in principal.Claims)
// {
//     _logger.LogInformation("{Type}: {Value}", claim.Type, claim.Value);
// }
//         return new AuthenticationState(principal);
//     }
//                 catch(Exception ex)
//                 {
//                     _logger.LogError(ex, "Error occurred while creating claims for authenticated user.");
//                 }
//                         return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));

    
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
