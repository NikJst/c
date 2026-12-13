using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyBlazorServerApp;
using MyProject.Tests;
using Respawn;
using Npgsql;

namespace MyApp.IntegrationTests;

[Collection("IntegrationTests")]
public class LikeServiceIntegrationTests : IClassFixture<IntegrationTestFactory>, IAsyncLifetime
{
    //IClassFixture который позволяет создать общий объект (фикстуру) один раз и переиспользовать его во всех тестах одного тестового класса.
    //он выносит создание тяжелого объекта на уровень всего класса.
    //в этот кэш попадет только сам тип <IntegrationTestWebAppFactory> с обьявленными в нем полями
    private readonly string _connectionString;
    private readonly IServiceScope _scope;
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    private readonly ILikeService _likeService;
    private ApplicationDbContext? _db;

    // xUnit сам создаст фабрику один раз и передаст её сюда в конструктор
    public LikeServiceIntegrationTests(IntegrationTestFactory factory)
    {
        _connectionString = factory.ConnectionString;
        _scope = factory.Services.CreateScope();
        // Сохраняем фабрику контекстов в поле класса
        _dbFactory = factory.Services.GetRequiredService<IDbContextFactory<ApplicationDbContext>>();

        // Достаём тестируемый сервис
        // _postService = _scope.ServiceProvider.GetRequiredService<IPostService>();
        _likeService = _scope.ServiceProvider.GetRequiredService<ILikeService>();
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

    public async Task DisposeAsync()
    {
        await _db.DisposeAsync();
        _scope.Dispose();
    }

    [Fact]
    public async Task ToggleLike_Liked_LikeFromDb()
    {
        //Arrange
        _db = await _dbFactory.CreateDbContextAsync();
        var me = new User("TestAuthor1");
        await _db.Users.AddAsync(me);
        await _db.SaveChangesAsync();

        var user = new User("TestAuthor2");
        await _db.Users.AddAsync(user);
        await _db.SaveChangesAsync();

        var post = PostTestData.CreatePost(user.Id);
        _db.Posts.Add(post);
        await _db.SaveChangesAsync();
        //act
        await _likeService.ToggleLike(me.Id, post.Id, user.Id);
        //assert
        var like = await _db.Likes.FirstOrDefaultAsync(l => l.UserId == me.Id && l.PostId == post.Id);

        var notif = await _db.Notifications.FirstOrDefaultAsync(n => n.SenderId == me.Id);
        Assert.NotNull(like);
        Assert.NotNull(notif);

        Assert.Equal(notif.UserId, user.Id);
        Assert.Equal(notif.SenderId, me.Id);


    }
    [Fact]
    public async Task ToggleLike_NotLiked_LikeFromDb()
    {
        //Arrange
        _db = await _dbFactory.CreateDbContextAsync();
        //тот кто ставит
        var me = new User("TestAuthor1");
        await _db.Users.AddAsync(me);
        await _db.SaveChangesAsync();
        //кому ставим
        var user = new User("TestAuthor2");
        await _db.Users.AddAsync(user);
        await _db.SaveChangesAsync();
        //создаем пост
        var post = PostTestData.CreatePost(user.Id);
        _db.Posts.Add(post);
        await _db.SaveChangesAsync();
        //act
        //просто лайк и обратно
        await _likeService.ToggleLike(me.Id, post.Id, user.Id);
        await _likeService.ToggleLike(me.Id, post.Id, user.Id);
        //assert
        var like = await _db.Likes.FirstOrDefaultAsync(l => l.UserId == me.Id && l.PostId == post.Id);
        //уведомления проверены в пред тесте

        // var notif = await _db.Notifications.FirstOrDefaultAsync(n => n.SenderId == me.Id);
        Assert.Null(like);
        // Assert.NotNull(notif);


    }
}