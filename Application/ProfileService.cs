using System.Linq.Expressions;

public interface IProfileService
{
    Task<ProfileEditDto> PatchUserInfo(ProfileEditDto profileDto);
    // Task<ProfileInfoDto> GetTargetProfile(string username, User user);
    Task<List<ViewPostDto>> GetUserActivity(string me, char i, string username);
}

public class ProfileService : IProfileService
{
    private readonly ApplicationDbContext dbContext;
    private readonly ILogger<ProfileService> logger;
    private readonly IDbContextFactory<ApplicationDbContext>  dbContextFactory;


    public ProfileService(ApplicationDbContext dbContext, ILogger<ProfileService> logger, IDbContextFactory<ApplicationDbContext> dbContextFactory)
    {
        this.dbContext = dbContext;
        this.logger = logger;
        this.dbContextFactory = dbContextFactory;
    }
    public async Task<User> GetTargetUser(string username)
    {
        logger.LogWarning($"GetTargetUser called with username: {username}");
        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Username == username);
        System.Console.WriteLine("получили имя {}");
        if (user == null)
        {
            logger.LogWarning("Пользователь не найден");
        }
        return user!;
    }
    public async Task<ProfileEditDto> PatchUserInfo(ProfileEditDto profileDto)
    {
        try
        {
        var dbContext = dbContextFactory.CreateDbContext();
        
        var me = await dbContext.Users.FirstAsync(u => u.Id == profileDto.UserId);

        var dto = new ProfileEditDto
        {
            Username = profileDto.Username,
            Age = profileDto.Age,
            Description = profileDto.Description,

        };
        me.Username = dto.Username;
        await dbContext.SaveChangesAsync();

        return dto;
}
catch(Exception ex)
        {
            logger.LogError(ex, "Ошибка при обновлении профиля В СЕРВИСЕ");
            throw;
        }
    }
    public async Task<ProfileInfoDto> GetTargetProfile(string username, User user)
    // таким образом получается что у нас один объект ProfileDto для всех операций, но с разным содержимым
    {
        
        var someUser = await GetTargetUser(username);
        // Считаем посты пользователя
        var postCountProfile = await dbContext.Posts
        .Where(p => p.UserId == someUser.Id)
        .CountAsync();
        // Считаем созданные лайки пользователя
        var likesCountProfile = await dbContext.Likes
        .Where(l => l.UserId == someUser.Id)
        .CountAsync();
        var bookmarksCountProfile = await dbContext.Bookmarks
        .Where(b => b.UserId == someUser.Id)
        .CountAsync();


        if (user.Id == someUser.Id)// если это наш профиль
        {
            return new ProfileInfoDto
            {
                UserId = someUser.Id,// тебе нужен
                Username = username,
                Header = someUser.Header,
                Description = someUser.Description,
                Age = someUser.Age,


                Interests = someUser.Interests,

                PostCount = postCountProfile,
                LikesCount = likesCountProfile,
                BookmarksCount = bookmarksCountProfile
            };
        }
        else
        {
            return new ProfileInfoDto
            {
                // тебе не нужны эти данные для чужого профиля
                UserId = someUser.Id,
                Username = username,
                Header = someUser.Header,
                Description = someUser.Description,
                Age = someUser.Age,
                Interests = someUser.Interests,

                PostCount = postCountProfile,
                LikesCount = likesCountProfile,
                BookmarksCount = bookmarksCountProfile
            };
        }
    }


    public async Task<List<ViewPostDto>> GetUserActivity(string me, char i, string username)
    {
        var dbContext = dbContextFactory.CreateDbContext();
        var targetuser = await dbContext.Users.FirstOrDefaultAsync(u => u.Username == username);

        switch (i)
        {
            case '1':
                var query = dbContext.Posts
                .Where(p => p.UserId == targetuser.Id);

                var result = await query.Select(CreateExpression()).ToListAsync();
                logger.LogWarning("Case 1 completed, returned {Count} posts", result.Count);
                // logger.LogWarning("SQL Query: {SqlText}", query.ToQueryString());
                var sql = query.ToQueryString();
                Console.WriteLine(sql);
                return result;
            // case '2':
            //     var query1 = dbContext.Posts
            //     .Where(p => p.Bookmarks.Any(b => b.UserId == targetuser.Id));

            //     var result1 = await query1.Select(CreateExpression().ToListAsync());
            //     logger.LogWarning("Case 2 completed, returned {Count} posts", result1.Count);

            //     string sqlText1 = query1.ToQueryString();
            //     logger.LogWarning("SQL Query: {SqlText}", sqlText1);
            //     var sql1 = query1.ToQueryString();
            //     Console.WriteLine(sql1);
            //     return result1;
            // case '3':
            //     var query2 = dbContext.Posts
            //     .Where(l => l.Likes
            //     .Any(b => b.UserId == targetuser.Id));

            //     var result2 = await query2.Select(CreateExpression(me.Id, logger)).ToListAsync();
            //     logger.LogWarning("Case 3 completed, returned {Count} posts", result2.Count);

            //     string sqlText2 = query2.ToQueryString();
            //     // logger.LogWarning("SQL Query: {SqlText}", sqlText2);
            //     var sql2 = query2.ToQueryString();
            //     Console.WriteLine(sql2);
            //     return result2;
            default:
                logger.LogWarning("Unknown option: {Option}", i);
                return new List<ViewPostDto>();
        }
    }
    public Expression<Func<Post, ViewPostDto>> CreateExpression()
    {
        return post => new ViewPostDto
        {
            UserId = post.UserId,
            Username = post.User.Username,
            PostId = post.Id,
            Text = post.Text,
            Title = post.Title,
            // MyLike = post.Likes.Any(l => l.PostId == post.Id && l.UserId == userId),
            // LikesCount = post.Likes.Count(l => l.PostId == post.Id),
            // MyBookmark = post.Bookmarks.Any(b => b.PostId == post.Id && b.UserId == userId),
            IsPublished = post.IsPublished,
            CreatedAt = post.CreatedAt
        };
    }
}