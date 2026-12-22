public interface ILikeService
{
    Task<bool> ToggleLike(Guid me, Guid postId, Guid user);
    Task<int> GetLikeCount(Guid postId);
}
public class LikeService : ILikeService
{
    private readonly ILogger<LikeService> _logger;
    private readonly IDbContextFactory<ApplicationDbContext> dbContextFactory;
    private readonly INotificationsService _notificationsService;
    private readonly ICurrentUserService _currentUserService;
    public LikeService(ILogger<LikeService> logger, INotificationsService notificationsService, IDbContextFactory<ApplicationDbContext> dbContextFactory, ICurrentUserService currentUserService)
    {
        _logger = logger;
        this.dbContextFactory = dbContextFactory;
        _notificationsService = notificationsService;
        _currentUserService = currentUserService;
    }



    public async Task<bool> ToggleLike(Guid userId, Guid postId, Guid user)
    {
        var currentUserId = await _currentUserService.GetUserIdAsync();
        if (currentUserId is null)
            throw new UnauthorizedAccessException("An authenticated user is required.");

        var _context = dbContextFactory.CreateDbContext();
        var like = await _context.Likes.FirstOrDefaultAsync(l => l.UserId == currentUserId.Value && l.PostId == postId);
        if (like is not null)
        {
            _context.Likes.Remove(like);
            await _context.SaveChangesAsync();// сохраняем изменения в базе данных
            return true;
        }
        else
        {
            var setlike = new Like(currentUserId.Value, postId);
            await _context.Likes.AddAsync(setlike);
            await _context.SaveChangesAsync();// сохраняем изменения в базе данных
            try
            {
                await _notificationsService.CreateNotification(currentUserId.Value, postId, user, NotificationType.Like, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Произошел сбой при отправлке уведомления в сервис");
            }
        }


        return true;
    }
    public async Task<int> GetLikeCount(Guid postId)
    {
        var _context = dbContextFactory.CreateDbContext();
        var count = await _context.Likes.CountAsync(l => l.PostId == postId);
        _logger.LogInformation($"Пост {postId} имеет {count} лайков");
        return count;
    }

}