using Microsoft.EntityFrameworkCore;

public interface IReplyService
{
    Task<bool> TogglyReply(Guid userId, Guid postId);
}

public class ReplyService : IReplyService
{
    private readonly ILogger<ReplyService> _logger;
    private readonly IDbContextFactory<ApplicationDbContext> _dbContextFactory;
    private readonly INotificationsService _notificationsService;
    private readonly ICurrentUserService _currentUserService;

    public ReplyService(ILogger<ReplyService> logger, IDbContextFactory<ApplicationDbContext> dbContextFactory, INotificationsService notificationsService, ICurrentUserService currentUserService)
    {
        _logger = logger;
        _dbContextFactory = dbContextFactory;
        _notificationsService = notificationsService;
        _currentUserService = currentUserService;
    }

    public async Task<bool> TogglyReply(Guid userId, Guid postId)
    {
        var currentUserId = await _currentUserService.GetUserIdAsync();
        if (currentUserId is null)
            throw new UnauthorizedAccessException("An authenticated user is required.");

        await using var context = await _dbContextFactory.CreateDbContextAsync();
        var receiverId = await context.Posts
        .Where(post => post.Id == postId).Select(post => post.UserId).FirstOrDefaultAsync();
        try
        {
            await _notificationsService.CreateNotification(currentUserId.Value, postId, receiverId, NotificationType.Reply, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Не удалось создать уведомление об ответе от пользователя {UserId} для поста {PostId}", currentUserId.Value, postId);
        }
        return true;
    }
}
