using MyBlazorServerApp;
var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"),
    npgsqlOptions => npgsqlOptions.EnableRetryOnFailure()));


// builder.Services.AddScoped<IUserService, UserService>();
// builder.Services.AddScoped<ILikeService, LikeService>();
// builder.Services.AddScoped<IBookmarkService, BookmarkService>();
builder.Services.AddScoped<IPostService, PostService>();
// builder.Services.AddScoped<IProfileService, ProfileService>();
// // builder.Services.AddScoped<IOnlineService, OnlineService>();
// builder.Services.AddScoped<ISearchService, SearchService>();
// // builder.Services.AddTransient<IActionService, ActionService>();
    
var app = builder.Build();
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();