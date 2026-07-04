
using MyApp.Core.Security;
using static MyBlazorServerApp.Components.Pages.Register;

interface IRegistration
{
    public Task AddNewUser(RegisterInputModel registerInputModel);
}
public class Registration : IRegistration
{
private IHasher hasher;
private readonly IDbContextFactory<ApplicationDbContext> dbContextFactory;
private readonly ILogger<Registration> logger;


    public Registration (IDbContextFactory<ApplicationDbContext> dbContextFactory, ILogger<Registration> logger, IHasher hasher)
    {
        this.dbContextFactory = dbContextFactory;
        this.logger = logger;
        this.hasher = hasher;
    }
    
    public async Task AddNewUser(RegisterInputModel registerInputModel)
    {

        var hash = await hasher.RegisterAsync(registerInputModel.Password);
        // registerInputModel.Password
        // registerInputModel.Username
        logger.LogWarning("зашли в рег");
        var user = new User(string.Empty)
         {
            // Username = "User_" + newUserId.ToString()[..Math.Min(5, newUserId.ToString().Length)],
            CreatedAt = DateTime.UtcNow,

            Username = registerInputModel.Username,
            PasswordHash = hash
        };

        using var dbcontext = await dbContextFactory.CreateDbContextAsync();
        // "PasswordHash" 
        logger.LogWarning("создали фабрику");
        var addNewUser = await dbcontext.Users.AddAsync(user);
        await dbcontext.SaveChangesAsync();
        logger.LogWarning("user добавлен!");
    }
}