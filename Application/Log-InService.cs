
using System.Linq.Expressions;
using FluentResults;
interface ILogin
{
    public Task<Result<(bool, Guid)>> Login(LoginDto loginDto);
}
public class Verify : ILogin
{
    private readonly IDbContextFactory<ApplicationDbContext> dbContextFactory;
    private readonly Func<string, string, bool> _verifyPassword;
    private readonly ILogger<Verify> logger;
    private readonly CookieSignInService signInService;

    public Verify(Func<string, string, bool> verifyPassword, IDbContextFactory<ApplicationDbContext> dbContextFactory, ILogger<Verify> logger, CookieSignInService signInService)
    {
        _verifyPassword = verifyPassword;
        this.dbContextFactory = dbContextFactory;
        this.logger = logger;
        this.signInService = signInService;
    }
    public async Task<Result<(bool, Guid)>> Login(LoginDto loginDto)
    {
        Guid userId = Guid.Empty;
        string username = "";
        string passwordHash = "";

        var dbContext = await dbContextFactory.CreateDbContextAsync();

        // Используем var, так как тип анонимный
        var dbResult = await dbContext.Users
            .Where(u => u.Username == loginDto.Username)
            .Select(u => new { u.Id, u.PasswordHash, u.Username })
            .FirstOrDefaultAsync();

        if (dbResult == null)
            return Result.Fail<(bool, Guid)>("Ошибка БД.");

        bool res = _verifyPassword(loginDto.Password, dbResult.PasswordHash);
        if (!res)
            return Result.Ok((res, dbResult.Id));
        else
            return Result.Fail<(bool, Guid)>("неверный логин или пароль");
    }
}