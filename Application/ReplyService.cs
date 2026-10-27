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

    public ReplyService(
        ILogger<ReplyService> logger,
        IDbContextFactory<ApplicationDbContext> dbContextFactory,
        INotificationsService notificationsService)
    {
        _logger = logger;
        _dbContextFactory = dbContextFactory;
        _notificationsService = notificationsService;
    }

    public async Task<bool> TogglyReply(Guid userId, Guid postId)
    {
        _logger.LogInformation(
            "Creating reply notification from user {UserId} for post {PostId}",
            userId,
            postId);

        await using var context = await _dbContextFactory.CreateDbContextAsync();
        var receiverId = await context.Posts
            .Where(post => post.Id == postId)
            .Select(post => (Guid?)post.UserId)
            .FirstOrDefaultAsync();

        if (receiverId is null)
        {
            _logger.LogWarning(
                "Cannot create reply notification: post {PostId} was not found",
                postId);
            return false;
        }

        try
        {
            await _notificationsService.CreateNotification(
                userId,
                postId,
                receiverId.Value,
                NotificationType.Reply,
                null);

            _logger.LogInformation(
                "Created reply notification from user {UserId} for post {PostId} to user {ReceiverId}",
                userId,
                postId,
                receiverId.Value);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to create reply notification from user {UserId} for post {PostId}",
                userId,
                postId);
            throw;
        }

        return true;
    }
}
