
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Authentication.Cookies;
using MyApp.Core.Security;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Radzen;


var builder = WebApplication.CreateBuilder(args);
#if DEBUG
builder.Services.AddHttpClient("UnsafeClient")
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback =
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
    });
#endif
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

builder.Services.AddHttpLogging(logging =>
{
    // Здесь можно настроить, что именно логировать (опционально)
    logging.LoggingFields = Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.All;
});
builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login"; // Куда редиректить, если нет доступа
        options.ExpireTimeSpan = TimeSpan.FromDays(14); // Сколько помнить пользователя
    });

builder.Services.AddSingleton<Func<string, string>>(
provider => plainPassword => BCrypt.Net.BCrypt.HashPassword(plainPassword, workFactor: 12));

builder.Services.AddSingleton<Func<string, string, bool>>((password, hash) =>
    BCrypt.Net.BCrypt.Verify(password, hash)
);
builder.Services.AddSignalR();
builder.Services.AddAuthorization();
builder.Services.AddRadzenComponents();
// builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<IHasher, Hasher>();
builder.Services.AddScoped<ILogin, Verify>();
// 1. Включаем встроенную каскадную раздачу состояния авторизации для всего приложения
builder.Services.AddCascadingAuthenticationState();
// 2. Регистрируем наш созданный класс как главный провайдер авторизации
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();
builder.Services.AddScoped<ILikeService, LikeService>();
builder.Services.AddScoped<IBookmarkService, BookmarkService>();
builder.Services.AddScoped<IReplyService, ReplyService>();
builder.Services.AddScoped<IPostService, PostService>();
builder.Services.AddScoped<IProfileService, ProfileService>();
// // builder.Services.AddScoped<IOnlineService, OnlineService>();
// builder.Services.AddScoped<ISearchService, SearchService>();
builder.Services.AddTransient<IActionService, ActionService>();
builder.Services.AddTransient<IHighlightService, HighlightService>();
builder.Services.AddScoped<IRegistration, Registration>();
builder.Services.AddScoped<CookieSignInService, CookieSignInService>();
builder.Services.AddScoped<ProtectedSessionStorage>();
builder.Services.AddScoped<IPostState, PostState>();
builder.Services.AddScoped<CircuitHandler, OnlineCircuitHandler>();
builder.Services.AddScoped<IChatService, ChatService>();
builder.Services.AddSingleton<OnlineUsers, OnlineUsers>();
builder.Services.AddSingleton<INotificationsService, NotificationsService>();


builder.Services.AddScoped<CookieSignInService>();
builder.Services.AddControllers();

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.MapControllers();

// app.UseHttpsRedirection();

app.UseHttpLogging();
app.MapHub<NotificationHub>("/notificationHub");
app.MapHub<ChatHub>("/chatNotificationHub");
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
public partial class Program { }
