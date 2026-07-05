namespace MyApp.Core.Security;
public interface IHasher 
{
    public Task<string> HashPassword(string plainPassword);
}
public class Hasher : IHasher
{
    private readonly Func<string, string> hasher;
    public Hasher(Func<string, string> hasher)
    {
        this.hasher = hasher;
    }
    public async Task<string> HashPassword(string plainPassword)
    {
        System.Console.WriteLine("приняли пароль на хэш, отдаем делегату... ");
        // Получаем делегат с указатеелм на готовую функцию
        string hashedPassword = hasher(plainPassword);
        System.Console.WriteLine(hashedPassword);
        // Сохранение в БД...
        return hashedPassword;

    }
}