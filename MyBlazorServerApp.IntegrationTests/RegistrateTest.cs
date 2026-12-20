using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyBlazorServerApp;
using MyProject.Tests;
using Respawn;
using Npgsql;

namespace MyApp.IntegrationTests;

public class RegistrateServiceIntegrationTests : IClassFixture<IntegrationTestFactory>, IAsyncLifetime
{
    //IClassFixture который позволяет создать общий объект (фикстуру) один раз и переиспользовать его во всех тестах одного тестового класса.
    //он выносит создание тяжелого объекта на уровень всего класса.
    //в этот кэш попадет только сам тип <IntegrationTestWebAppFactory> с обьявленными в нем полями
    private readonly string _connectionString;
    private readonly IServiceScope _scope;
    private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;
    private readonly IRegistration registration;
    private ApplicationDbContext? _db;

    // xUnit сам создаст фабрику один раз и передаст её сюда в конструктор
    public RegistrateServiceIntegrationTests(IntegrationTestFactory factory)
    {
        _connectionString = factory.ConnectionString;
        _scope = factory.Services.CreateScope();
        // Сохраняем фабрику контекстов в поле класса
        _dbFactory = factory.Services.GetRequiredService<IDbContextFactory<ApplicationDbContext>>();

        // Достаём тестируемый сервис
        registration = _scope.ServiceProvider.GetRequiredService<IRegistration>();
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
    //имя занято
    public async Task RegistrateUser_InvalidData_ExistingUser_Reject()
    {
        _db = await _dbFactory.CreateDbContextAsync();

        RegisterInputModel registerInputModel = new()
        {
            Username = "TestAuthor",
            Password = "Password123!",
            ConfirmPassword = "Password123!",

        };
        string myUsername = "TestAuthor";
        var user = new User(myUsername);
        await _db.Users.AddAsync(user);
        await _db.SaveChangesAsync();

        //ACT
        var (IsSuccess, Error, UserId) = await registration.RegistrateUser(registerInputModel);
        Assert.True(!IsSuccess);
        Assert.Null(UserId);
    }

    // [Theory]
    // [InlineData("TestAuthor", "123", "123")]
    // [InlineData(" ", "ValidPasword", "ValidPasword")]
    // [InlineData("TestAuthor", "ValidPasword", "123")]
    // [InlineData("TestAuthor", "TestAuthor", "TestAuthor")]
    // [InlineData("TestAuthor", "AAAAAA", "AAAAAA")]
    // //плохое имя, пароль, пароли не совпадают, пароль и логин совпадают, 
    // public async Task RegistrateUser_InvalidPasswordOrUsername_Reject(string username, string password, string confirmPassword)
    // {
    //     _db = await _dbFactory.CreateDbContextAsync();
    //     var user = new User(username);
    //     await _db.Users.AddAsync(user);
    //     await _db.SaveChangesAsync();
    //     RegisterInputModel registerInputModel = new()
    //     {
    //         Username = username,
    //         Password = password,
    //         ConfirmPassword = confirmPassword,
    //     };

    //     //ACT
    //     var (IsSuccess, Error) = await registration.RegistrateUser(registerInputModel);
    //     Assert.True(!IsSuccess);
    // }

    [Fact]
    //все ок
    public async Task RegistrateUser_ValidData_Success()
    {
        _db = await _dbFactory.CreateDbContextAsync();
        string username = "TestAuthor";
        var user = new User(username);
        await _db.Users.AddAsync(user);
        await _db.SaveChangesAsync();


        RegisterInputModel registerInputModel = new()
        {
            Username = "NewUser",
            Password = "Password123!",
            ConfirmPassword = "Password123!",

        };

        //ACT
        var (IsSuccess, Error, UserId) = await registration.RegistrateUser(registerInputModel);
        Assert.True(IsSuccess);
        Assert.NotNull(UserId);
        var registeredUser = await _db.Users.SingleAsync(u => u.Username == registerInputModel.Username);
        Assert.Equal(registeredUser.Id, UserId.Value);
    }


}