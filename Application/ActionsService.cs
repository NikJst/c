
// using System.Linq.Expressions;
// using Microsoft.AspNetCore.Mvc;
// using Microsoft.EntityFrameworkCore;

// namespace  .Application;

// public interface IActionService
// {
//     Task<ActionsDto> GetMyAction([FromQuery] string[] ids, User me);

//     // Task<IEnumerable<string>> GetOnlineUsersAsync();
// }

// public class ActionsDto
// {
//     public Dictionary<string, bool> FlagsMyLikes { get; set; }
//     public Dictionary<string, bool> FlagsMyBookmarks { get; set; }

//     // public bool Repost { get; set; }
// }
// public class ActionService : IActionService
// {
//     private readonly IUserService userService;
//     private readonly ApplicationDbContext dbContext;
//     private readonly ILogger logger;
//     public ActionService(IUserService userService, ILogger<ActionService> logger, ApplicationDbContext dbContext)
//     {
//         this.dbContext = dbContext;
//         this.logger = logger;
//         this.userService = userService;
//     }
//     public async Task<ActionsDto> GetMyAction([FromQuery] string[] ids, User me)
//     {

//         var idList = ids;
//         // .Split(',', StringSplitOptions.RemoveEmptyEntries).ToArray();

//         Dictionary<string, bool> flagsMyLikes = new Dictionary<string, bool>();
//         // flagsMyLikes.Clear();
//         Dictionary<string, bool> flagsMyBookmarks = new Dictionary<string, bool>();

//         foreach (var item in idList)
//         {
//             var x = Guid.TryParse(item, out Guid postid);
//             var ll = await dbContext.Likes.Where(l => l.UserId == me.Id && l.PostId == postid).AnyAsync();
//             if (!flagsMyLikes.ContainsKey(item))
//                 flagsMyLikes.TryAdd(item, ll);


//             var bb = await dbContext.Bookmarks.Where(b => b.UserId == me.Id && b.PostId == postid).AnyAsync();
//             if (!flagsMyBookmarks.ContainsKey(item))
//                 flagsMyBookmarks.TryAdd(item, bb);
//         }

//         // logger.LogWarning($"создается dto ations с параметрами: {flagsMyLikes.}");
//         return new ActionsDto
//         {
//             FlagsMyLikes = flagsMyLikes,
//             FlagsMyBookmarks = flagsMyBookmarks
//         };

//     }
// }