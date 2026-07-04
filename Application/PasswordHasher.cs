namespace MyApp.Core.Security;
public interface IHasher 
{
    public Task<string> RegisterAsync(string plainPassword);
}
public class Hasher : IHasher
{
    private readonly Func<string, string> hasher;
    public Hasher(Func<string, string> hasher)
    {
        this.hasher = hasher;
    }
    public async Task<string> RegisterAsync(string plainPassword)
    {
        System.Console.WriteLine("приняли пароль на хэш, отдаем делегату... ");
        // Получаем делегат с указатеелм на готовую функцию
        string hashPassword = hasher(plainPassword);
        System.Console.WriteLine(hashPassword);
        // Сохранение в БД...
        return hashPassword;

    }
}