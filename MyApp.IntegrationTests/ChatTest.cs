using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyBlazorServerApp;
using MyProject.Tests;
using Respawn;
using Npgsql;

namespace MyApp.IntegrationTests;

public class ChatServiceIntegrationTests : IClassFixture<IntegrationTestFactory>, IAsyncLifetime
{
    //IClassFixture который позволяет создать общий объект (фикстуру) один раз и переиспользовать его во всех тестах одного тестового класса.
    //он выносит создание тяжелого объекта на уровень всего класса.
    //в этот кэш попадет только сам тип <IntegrationTestWebAppFactory> с обьявленными в нем полями
    private readonly string _connectionString;
    private readonly IServiceScope _scope;
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    private ApplicationDbContext? _db;
    private readonly IChatService _chatService;

    // xUnit сам создаст фабрику один раз и передаст её сюда в конструктор
    public ChatServiceIntegrationTests(IntegrationTestFactory factory)
    {
        _connectionString = factory.ConnectionString;
        _scope = factory.Services.CreateScope();
        // Сохраняем фабрику контекстов в поле класса
        _dbFactory = factory.Services.GetRequiredService<IDbContextFactory<ApplicationDbContext>>();

        // Достаём тестируемый сервис
        _chatService = _scope.ServiceProvider.GetRequiredService<IChatService>();
    }

    //Перед каждым тестом xUnit создает новый экземпляр тестового класса, но передает в его конструктор один и тот же готовый экземпляр T.
    public async Task InitializeAsync()
    {
        //код очистки
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();

        var respawner = await Respawner.CreateAsync(connection, new RespawnerOptions
        {
            DbAdapter = DbAdapter.Postgres,
            SchemasToInclude = ["public"]
        });

        await respawner.ResetAsync(connection); // Очищает все таблицы за 5 мс
    }

    [Theory]
    [InlineData("Test message 1")]
    public async Task SendMessageAsync_AcceptsDifferentMessages(string message)
    {
        _db = await _dbFactory.CreateDbContextAsync();
        var user = new User("TestAuthor1");
        await _db.Users.AddAsync(user);
        await _db.SaveChangesAsync();

        _db = await _dbFactory.CreateDbContextAsync();
        var user2 = new User("TestAuthor2");
        await _db.Users.AddAsync(user2);
        await _db.SaveChangesAsync();


        var (room, _) = await _chatService.CreateRoomAsync(user.Id, user2.Id);
        ChatMessage? sentMessage = await _chatService.SendMessageAsync(room, user.Id, message, null, CancellationToken.None);

        Assert.NotNull(sentMessage);
    }

    public async Task DisposeAsync()
    {
        await _db.DisposeAsync();
        _scope.Dispose();
    }

}