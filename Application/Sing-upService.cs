
using MyApp.Core.Security;
using static MyBlazorServerApp.Components.Pages.Register;

interface IRegistration
{
    public Task<string> RegistrateUser(RegisterInputModel registerInputMode, string oldusername);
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

    public async Task<string> RegistrateUser(RegisterInputModel registerInputModel, string username)
    {
        System.Console.WriteLine(username);
        System.Console.WriteLine("получен пароль" + registerInputModel.Password);
        var hash = await hasher.HashPassword(registerInputModel.Password); //вызвали вспомогательный сервис
        logger.LogInformation("отдали пароль на хэш");
        System.Console.WriteLine(hash);

        //здесь найти юзера по имени и записать новые даеные в бд под тот же userID

        using var dbcontext = await dbContextFactory.CreateDbContextAsync(); //создаем новый контекст
                                                                             //получаем пользователя, обновляем данные, savechange
                                                                             // var user = await dbcontext.Users.FirstOrDefaultAsync(u => u.Username == username);

        var newUserId = Guid.NewGuid();
        var newUser = new User(string.Empty)
        {
            Role = "User",
            Id = newUserId,
            Username = registerInputModel.Username,
            PasswordHash = hash,
        };
        await dbcontext.Users.AddAsync(newUser);
        await dbcontext.SaveChangesAsync();
        logger.LogInformation($"User создан в базе {newUser.Username}");
        return newUser.Id.ToString(); // Return the user ID instead of username
        throw new InvalidOperationException("Невозможно зарегестрировать пользователя");
    }
}