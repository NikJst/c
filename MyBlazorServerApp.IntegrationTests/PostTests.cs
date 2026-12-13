using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyBlazorServerApp;
using MyProject.Tests;
using Respawn;
using Npgsql;

namespace MyApp.IntegrationTests;

public class PostServiceIntegrationTests : IClassFixture<IntegrationTestFactory>, IAsyncLifetime
{
    //IClassFixture который позволяет создать общий объект (фикстуру) один раз и переиспользовать его во всех тестах одного тестового класса.
    //он выносит создание тяжелого объекта на уровень всего класса.
    //в этот кэш попадет только сам тип <IntegrationTestWebAppFactory> с обьявленными в нем полями
    private readonly string _connectionString;
    private readonly IServiceScope _scope;
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    private readonly IPostService _postService;
    private ApplicationDbContext? _db;

    // xUnit сам создаст фабрику один раз и передаст её сюда в конструктор
    public PostServiceIntegrationTests(IntegrationTestFactory factory)
    {
        _connectionString = factory.ConnectionString;
        _scope = factory.Services.CreateScope();
        // Сохраняем фабрику контекстов в поле класса
        _dbFactory = factory.Services.GetRequiredService<IDbContextFactory<ApplicationDbContext>>();

        // Достаём тестируемый сервис
        _postService = _scope.ServiceProvider.GetRequiredService<IPostService>();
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

    [Theory]
    [InlineData("", false)]          // Пустая строка -> не должен сохраниться
    [InlineData("   ", false)]       // Пробелы -> не должен сохраниться
    [InlineData(null, false)]        // null -> не должен сохраниться
    [InlineData("Нормальный пост", true)] // Валидный текст -> должен сохраниться
    public async Task CreatePost_InvalidText_ShouldNotSavePost(string text, bool shouldBeSaved)
    {
        // Act & Assert
        _db = await _dbFactory.CreateDbContextAsync();
        var user = new User("TestAuthor");
        await _db.Users.AddAsync(user);
        await _db.SaveChangesAsync(); // После этой строчки EF Core сам заполнит user.Id!


        await _postService.CreatePostAsync(text, user.Id);
        // Assert — проверяем реальное наличие записи в базе
        var existsInDb = await _db.Posts.AnyAsync(p => p.Text == text);
        Assert.Equal(shouldBeSaved, existsInDb);
        // ИЛИ если проверяем через мок репозитория, что метод Save не вызывался:
        // repoMock.Verify(r => r.Save(It.IsAny<Post>()), Times.Never);
    }
    [Fact]
    public async Task DeletePost_InvalidData_ShouldNotDeletePost()
    {
        //Arrange
        _db = await _dbFactory.CreateDbContextAsync();
        var user = new User("TestAuthor");
        await _db.Users.AddAsync(user);
        await _db.SaveChangesAsync();

        var post = PostTestData.CreatePost(user.Id);
        _db.Posts.Add(post);
        await _db.SaveChangesAsync();


        //Act
        await _postService.DeletePost(post.Id, user.Id);

        //Assert
        var deletePost = _db.Posts.FirstOrDefault(p => p.Id == post.Id && p.UserId == user.Id);
        Assert.Null(deletePost);

    }

    [Fact]
    public async Task GetAllPosts_ValidData_ShouldReturnAllPosts()
    {
        //Arrange
        //пользователь
        _db = await _dbFactory.CreateDbContextAsync();
        var user = new User("TestAuthor");
        await _db.Users.AddAsync(user);
        await _db.SaveChangesAsync();
        //добавим посты
        var posts = new List<Post>
    {
        PostTestData.CreatePost(user.Id),
        PostTestData.CreatePost(user.Id),
        PostTestData.CreatePost(user.Id)
    };
        _db.Posts.AddRange(posts);
        await _db.SaveChangesAsync();


        //Act
        var result = await _postService.GetAllPosts(1, 10, user.Id);

        //assert 
        Assert.Equal(3, result.Count);
        Assert.Contains(result, p => p.Text == "Тестовый пост");

    }

}

