interface ILogin
{
    public Task<bool> Login (LoginDto loginDto);
}
public class Verify : ILogin
{
    private readonly IDbContextFactory<ApplicationDbContext> dbContextFactory;
    private readonly Func<string, string, bool> _verifyPassword;
    private readonly ILogger<Verify> logger;

        public Verify(Func<string, string, bool> verifyPassword, IDbContextFactory<ApplicationDbContext> dbContextFactory, ILogger<Verify> logger)
        {
            _verifyPassword = verifyPassword;
            this.dbContextFactory = dbContextFactory;
            this.logger = logger;
        }

    public async Task<bool> Login(LoginDto loginDto)
    {
        var dbContext = await dbContextFactory.CreateDbContextAsync();
        var storedHash = await dbContext.Users.Where(u => u.Username == loginDto.Username).Select(u => u.PasswordHash).FirstOrDefaultAsync();

        logger.LogWarning("User logged in successfully");
        return _verifyPassword(loginDto.Password, storedHash);
    }
}