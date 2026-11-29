public interface ILikeService
{
    Task<bool> TogglyLike(Guid me, Guid postId, Guid user);
    // Task RemoveLikePost(Guid userId, Guid postId);
    Task<int> GetLikeCount(Guid postId);
    Task<bool> IsLikedByUser(Guid userId, Guid postId);
}
// переписать этот стыд. потом  
public class LikeService : ILikeService
{
    private readonly ILogger<LikeService> _logger;
    private readonly IDbContextFactory<ApplicationDbContext> dbContextFactory;
    private readonly INotificationsService _notificationsService;
    public LikeService(ILogger<LikeService> logger, INotificationsService notificationsService, IDbContextFactory<ApplicationDbContext> dbContextFactory)
    {
        _logger = logger;
        this.dbContextFactory = dbContextFactory;
        _notificationsService = notificationsService;
    }



    public async Task<bool> TogglyLike(Guid userId, Guid postId, Guid user)
    {
        var _context = dbContextFactory.CreateDbContext();
        var like = await _context.Likes.FirstOrDefaultAsync(l => l.UserId == userId && l.PostId == postId);
        if (like is not null)
        {
            _context.Likes.Remove(like);
            await _context.SaveChangesAsync();// сохраняем изменения в базе данных
            return true;
        }
        else
        {
            var setlike = new Like(userId, postId);
            await _context.Likes.AddAsync(setlike);
            await _context.SaveChangesAsync();// сохраняем изменения в базе данных
            // запускаем поток в фоне и не ждем его
            _ = Task.Run(async () =>
            {
                try
                {
                    await _notificationsService.CreateNotification(userId, postId, user, NotificationType.Like, null);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Произошел сбой при отправлке уведомления в сервис");
                }
            });

            return true;
        }
    }

    public async Task<bool> IsLikedByUser(Guid userId, Guid postId)
    {
        var _context = dbContextFactory.CreateDbContext();
        var isLiked = await _context.Likes.AnyAsync(l => l.UserId == userId && l.PostId == postId);
        _logger.LogInformation($"Пост {postId} содержит лайк: {isLiked}");
        return isLiked;
    }
    public async Task<int> GetLikeCount(Guid postId)
    {
        var _context = dbContextFactory.CreateDbContext();
        var count = await _context.Likes.CountAsync(l => l.PostId == postId);
        _logger.LogInformation($"Пост {postId} имеет {count} лайков");
        return count;
    }

}