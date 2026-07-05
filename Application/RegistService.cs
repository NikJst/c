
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


    public Registration (IDbContextFactory<ApplicationDbContext> dbContextFactory, ILogger<Registration> logger, IHasher hasher)
    {
        this.dbContextFactory = dbContextFactory;
        this.logger = logger;
        this.hasher = hasher;
    }
    
    public async Task<string> RegistrateUser(RegisterInputModel registerInputModel, string oldusername)
    {
           var hash = await hasher.HashPassword(registerInputModel.Password); //вызвали вспомогательный сервис
            logger.LogWarning("отдали пароль на хэш");

        //здесь найти юзера по имени и записать новые даеные в бд под тот же userID
        //получаем username
        string username = oldusername; //мы его передали из claims в blazor
System.Console.WriteLine(username);

        using var dbcontext = await dbContextFactory.CreateDbContextAsync(); //создаем новый контекст
        //получаем пользователя, обновляем данные, savechange
        var user = await dbcontext.Users.FirstOrDefaultAsync(u => u.Username == username);
        if (user != null)
        {
        logger.LogWarning($"получили текущего user по его username: {username}");
            user.Username = registerInputModel.Username;
            user.PasswordHash = hash;
            user.Role = "Admin";
                await dbcontext.SaveChangesAsync();
                //обновиил данные через chandge tracker
                //Вы меняете роль в БД и уведомляете CustomAuthStateProvider (чтобы обновить память).
            }
            else
        {
            System.Console.WriteLine("user не найден");
        }
        logger.LogWarning($"User обновлен! {user.Username}");
        return user.Username;
    }
}