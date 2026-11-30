
using MyApp.Core.Security;
using static MyBlazorServerApp.Components.Pages.Register;

interface IRegistration
{
    public Task<string?> RegistrateUser(RegisterInputModel registerInputMode, string oldusername);
}
public class Registration : IRegistration
{
    private IHasher hasher;
    private readonly IDbContextFactory<ApplicationDbContext> dbContextFactory;
    private readonly ILogger<Registration> logger;


    public Registration(IDbContextFactory<ApplicationDbContext> dbContextFactory, ILogger<Registration> logger, IHasher hasher)
    {
        this.dbContextFactory = dbContextFactory;
        this.logger = logger;
        this.hasher = hasher;
    }

    public async Task<string?> RegistrateUser(RegisterInputModel registerInputModel, string username)
    {
        using var dbcontext = await dbContextFactory.CreateDbContextAsync();
        User? user = await dbcontext.Users.FirstOrDefaultAsync(u => u.Username == username);
        if (user is null)
            return null;

        var hash = await hasher.HashPassword(registerInputModel.Password); //вызали вспомогательный сервис

        var newUser = new User(string.Empty)
        {
            Role = "User",
            Id = Guid.NewGuid(),
            Username = registerInputModel.Username,
            PasswordHash = hash,
        };
        await dbcontext.Users.AddAsync(newUser);
        await dbcontext.SaveChangesAsync();
        logger.LogInformation($"Новый User создан в базе, вышли из метод регистрации {newUser.Username}");
        return newUser.Id.ToString();

    }
}