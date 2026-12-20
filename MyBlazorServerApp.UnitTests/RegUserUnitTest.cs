using Moq;

namespace BlazorServerUnitTests;

using MyApp.Core.Security;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
public class UserServiceTests
{
    private readonly Registration _regService;

    public UserServiceTests()
    {
        var mockDb = new Mock<IDbContextFactory<ApplicationDbContext>>();
        var mockHasher = new Mock<IHasher>();
        var mockLogger = new Mock<ILogger<Registration>>();

        _regService = new Registration(mockDb.Object, mockLogger.Object, mockHasher.Object);
    }

    [Theory]
    [InlineData("TestAuthor", "123", "123")]//плохой пароль
    [InlineData(" ", "ValidPasword", "ValidPasword")]// плохое имя
    [InlineData("TestAuthor", "ValidPasword", "123")] // пароли не совпадают
    [InlineData("TestAuthor", "TestAuthor", "TestAuthor")]//пароль и логин совпадают, 
    [InlineData("AAAAAA", "ABABABA", "ABABABA")] // минимум 3 разных символа
    [InlineData("***^;,*^$%", "ValidPasword", "ValidPasword")] // запрещенные символы в логине 
    [InlineData("Имядолжнобытьот5до20символов", "ValidPasword", "ValidPasword")] // длинный логин
    public async Task RegistrateUser_InvalidPasswordOrUsername_Reject(string username, string password, string confirmPassword)
    {
        RegisterInputModel registerInputModel = new()
        {
            Username = username,
            Password = password,
            ConfirmPassword = confirmPassword,
        };

        //ACT
        var (IsSuccess, Error, UserId) = await _regService.RegistrateUser(registerInputModel);
        Assert.True(!IsSuccess);
        Assert.Null(UserId);
    }

}
