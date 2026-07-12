using System.ComponentModel.DataAnnotations;
public interface IActionService
{
    Task<HashSet<Guid>> GetMyAction(List<Guid> ids, Guid me);
}

public class ActionsDto
{
    public HashSet<Guid?> MyLikes { get; set; }
    // public Dictionary<Guid, bool> FlagsMyBookmarks { get; set; }

    // public bool Repost { get; set; }
}
public class ActionService : IActionService
{
    private readonly IUserService userService;
    private readonly ILogger logger;
    private readonly IDbContextFactory<ApplicationDbContext> dbContextFactory;
    public ActionService(IUserService userService,  IDbContextFactory<ApplicationDbContext> dbContextFactory, ILogger<ActionService> logger, ApplicationDbContext dbContext)
    {
        this.logger = logger;
        this.userService = userService;
        this.dbContextFactory = dbContextFactory;
    }
    public async Task<HashSet<Guid>> GetMyAction(List<Guid> ids, Guid me)
    {
        var dbContext = dbContextFactory.CreateDbContext();

        // foreach (var id in ids){Console.WriteLine($"ID постов: {id}");}

var likes = dbContext.Likes;
   foreach (var item in ids)
    {
        likes.Where(l => l.UserId == me && l.PostId == item);
    }
    return await likes.Select(l => l.PostId).ToHashSetAsync();

    }
}