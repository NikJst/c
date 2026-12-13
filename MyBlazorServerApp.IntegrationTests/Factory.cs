using System;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Testcontainers.PostgreSql;
using Xunit;

namespace MyProject.Tests;

public class IntegrationTestFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    // СЮДА ПОПАДАЕТ ШАГ 1 (как поле класса):
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .Build();
    // Публичное свойство, которое отдаёт сгенерированную контейнером строку подключения
    public string ConnectionString => _container.GetConnectionString();

    // СЮДА ПОПАДАЕТ ШАГ 2 (xUnit вызовет этот метод САМ перед запуском тестов):
    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        // создаем scope как аналог httpclient для времени жизни запроса поскольку app.run не запускается и запросы не приходят  
        using var scope = Services.CreateScope();
        // /GetRequiredService 
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.MigrateAsync();
    }
    // СЮДА ПОПАДАЕТ ШАГ 3 (подменяем строку подключения в приложении):
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        string connectionString = _container.GetConnectionString();
        // Здесь передаём connectionString в настройки DbContext...
        builder.ConfigureTestServices(services =>
    {
        // Удаляем старые регистрации DbContext и его фабрики
        services.RemoveAll(typeof(DbContextOptions<ApplicationDbContext>));
        services.RemoveAll(typeof(IDbContextFactory<ApplicationDbContext>));

        // Регистрируем именно AddDbContextFactory, как в Program.cs
        services.AddDbContextFactory<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString));
    });
    }
    // СЮДА ПОПАДАЕТ ШАГ 4 (xUnit вызовет этот метод САМ, когда все тесты закончатся):
    public new async Task DisposeAsync()
    {
        await _container.StopAsync();
    }
}
