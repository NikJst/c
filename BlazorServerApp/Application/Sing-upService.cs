
using System.ComponentModel.DataAnnotations;
using MyApp.Core.Security;
using static MyBlazorServerApp.Components.Pages.Register;

public interface IRegistration
{
    public Task<(bool IsSuccess, string? Error, Guid? UserId)> RegistrateUser(RegisterInputModel registerInputMode);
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

    public async Task<(bool IsSuccess, string? Error, Guid? UserId)> RegistrateUser(RegisterInputModel registerInputModel)
    {
        using var dbcontext = await dbContextFactory.CreateDbContextAsync();


        // Запускаем все атрибуты валидации (включая NotEqualTo и Compare)
        var validationResults = new List<ValidationResult>();
        // Чтобы привязать поле к контексту в дто
        var context = new ValidationContext(registerInputModel);

        if (!Validator.TryValidateObject(registerInputModel, context, validationResults, validateAllProperties: true))
        {
            // Возвращаем текст первой найденной ошибки
            return (false, validationResults[0].ErrorMessage, null);
        }



        User? user = await dbcontext.Users.FirstOrDefaultAsync(u => u.Username == registerInputModel.Username);
        if (user is not null)
            return (false, "Пользователь с таким именем уже существует", null);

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
        logger.LogInformation($"Новый User создан в базе, вышли из метод регистрации {newUser.Id}");
        return (IsSuccess: true, Error: null, UserId: newUser.Id);

    }
}