// using Microsoft.AspNetCore.Http;
// using Microsoft.EntityFrameworkCore;
// public interface IUserService
// {
//     Task<User> GetOrCreateUser(HttpContext context);
//     Guid? GetUserIdFromCookie(HttpContext context);
//     // Task<ViewUsersListDto> GetAllUsers();
// }
// public class UserService : IUserService
// {
//     private readonly ILogger<UserService> logger;
// private readonly IDbContextFactory<ApplicationDbContext> dbContextFactory;

//     public UserService(IDbContextFactory<ApplicationDbContext> dbContextFactory, ILogger<UserService> logger, ApplicationDbContext context)
//     {
//         this.logger = logger;
//         this.dbContextFactory = dbContextFactory;
//     }
//     public async Task<User> GetOrCreateUser(HttpContext httpcontext)
//     {
//         using var dbcontext = await dbContextFactory.CreateDbContextAsync();
//         // Проверяем, на наличие записи в cookie
//         var cookie = httpcontext.Request.Cookies["GuestId"];

//         if (cookie != null && Guid.TryParse(cookie, out var userId))
//         {
            
//             var findUser = await dbcontext.Users
            
//             .FirstOrDefaultAsync(u => u.Id == userId);
//             if (findUser != null && !findUser.IsGuest)
//                 return findUser;
//         }


//         var newUserId = Guid.NewGuid();
//         var user = new User(string.Empty)
//         {
//             Role = "Guest",
//             Id = newUserId,//одинаковые id 
//             Name = newUserId.ToString(), // одинаковые id 
//             Username = "Гость" + newUserId.ToString()[..Math.Min(5, newUserId.ToString().Length)],
//             IsGuest = true,
//             CreatedAt = DateTime.UtcNow
//         };

//         await dbcontext.Users.AddAsync(user);
//         await dbcontext.SaveChangesAsync();
//         httpcontext.Response.Cookies.Append("GuestId", user.Id.ToString());
//         logger.LogInformation("Создаем нового и отдаем cookie клиенту");
// System.Console.WriteLine("отдали user!");
//         return user; //целый обьект для использования в других методах


//     }

//     public Guid? GetUserIdFromCookie(HttpContext httpcontext)
//     {
//         var cookie = httpcontext.Request.Cookies["GuestId"];
//         if (cookie != null && Guid.TryParse(cookie, out var userId))
//         {
//             return userId;
//         }
//         return null;
//     }
// }
