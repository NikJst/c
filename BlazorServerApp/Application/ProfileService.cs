using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;

public interface IProfileService
{
    Task<ProfileEditDto> PatchUserInfo(ProfileEditDto profileDto);
    Task<ProfileInfoDto> GetTargetProfile(Guid username);
    Task<List<ViewPostDto>> GetUserActivity(string tab, Guid userId);
}

public class ProfileService : IProfileService
{

    private readonly ILogger<ProfileService> logger;
    private readonly IDbContextFactory<ApplicationDbContext> dbContextFactory;
    private readonly ICurrentUserService _currentUserService;


    public ProfileService(ILogger<ProfileService> logger,
    IDbContextFactory<ApplicationDbContext> dbContextFactory,
    ICurrentUserService currentUserService)
    {
        this.logger = logger;
        this.dbContextFactory = dbContextFactory;
        _currentUserService = currentUserService;
    }
    public async Task<User> GetTargetUser(Guid username)
    {
        var dbContext = dbContextFactory.CreateDbContext();


        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Id == username);

        // logger.LogInformation("Описание профиля: {Description}", user?.Description);
        // logger.LogInformation("ID пользователя: {Id}", user?.Id);

        if (user == null)
        { logger.LogError("Пользователь этой старницы не найден "); }

        return user;
    }


    public async Task<ProfileEditDto> PatchUserInfo(ProfileEditDto profileDto)
    {
        try
        {
            var currentUserId = await _currentUserService.GetUserIdAsync();
            if (currentUserId is null)
                throw new UnauthorizedAccessException("An authenticated user is required.");

            var dbContext = dbContextFactory.CreateDbContext();

            var me = await dbContext.Users.FirstAsync(u => u.Id == currentUserId.Value);

            var dto = new ProfileEditDto
            {
                Username = profileDto.Username,
                Age = profileDto.Age,
                Description = profileDto.Description,

            };
            me.Username = profileDto.Username;
            me.Description = profileDto.Description;
            logger.LogInformation($"Описание сохранено описание в БД {profileDto.Description}");
            await dbContext.SaveChangesAsync();

            return dto;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при обновлении профиля В СЕРВИСЕ");
            throw;
        }
    }
    public async Task<ProfileInfoDto> GetTargetProfile(Guid username)
    {
        // таким образом получается что у нас один объект ProfileDto для всех операций, но с разным содержимым
        // System.Console.WriteLine($"GetTargetProfile called with username: {username}");
        var dbContext = dbContextFactory.CreateDbContext();

        var someUser = await GetTargetUser(username);
        return new ProfileInfoDto
        {

            Username = someUser?.Username,
            Description = someUser?.Description,
            UserId = someUser!.Id,
        };
    }
    public async Task<List<ViewPostDto>> GetUserActivity(string tab, Guid Id)
    {
        var dbContext = dbContextFactory.CreateDbContext();
        var targetuser = await dbContext.Users.FirstOrDefaultAsync(u => u.Id == Id);

        List<ViewPostDto> result = new();
        switch (tab)
        {
            case "posts":
                List<ViewPostDto> posts = await dbContext.Posts
                .Where(p => p.UserId == targetuser.Id)
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new ViewPostDto
                {
                    UserId = p.UserId,
                    Username = p.User.Username,
                    PostId = p.Id,
                    Text = p.Text,
                    MarkupText = (MarkupString)p.Text,
                    IsPublished = p.IsPublished,
                    CreatedAt = p.CreatedAt
                })
                .ToListAsync();
                result = posts;
                break;

            case "likes":
                List<ViewPostDto> likes = await dbContext.Posts
                .Where(l => l.Likes
                .Any(b => b.UserId == targetuser.Id))
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new ViewPostDto
                {
                    UserId = p.UserId,
                    Username = p.User.Username,
                    PostId = p.Id,
                    Text = p.Text,
                    CreatedAt = p.CreatedAt,
                    MarkupText = (MarkupString)p.Text,
                    IsPublished = p.IsPublished
                })
                .ToListAsync();
                result = likes;
                break;

            case "bookmarks":
                IQueryable<ViewPostDto> bookmarksQ = dbContext.Posts
                    .Where(p => p.Bookmarks.Any(b => b.UserId == targetuser.Id)).OrderByDescending(p => p.CreatedAt)
                    .Select(p => new ViewPostDto
                    {
                        UserId = p.UserId,
                        Username = p.User.Username,
                        PostId = p.Id,
                        Text = p.Text,
                        CreatedAt = p.CreatedAt,
                        MarkupText = (MarkupString)p.Text,
                        IsPublished = p.IsPublished
                    });
                List<ViewPostDto> bookmarks = await bookmarksQ.ToListAsync();
                System.Console.WriteLine(bookmarksQ.ToQueryString());
                result = bookmarks;
                break;

        }
        return result;

        // logger.LogWarning("Unknown option: {Option}", activityType);
        // return new List<List<ViewPostDto>>();
    }
}