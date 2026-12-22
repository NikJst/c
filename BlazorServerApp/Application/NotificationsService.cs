using Microsoft.AspNetCore.SignalR;
public interface INotificationsService
{
    Task CreateNotification(Guid actorId, Guid? postId, Guid user, NotificationType type, bool? accepted);
    Task DeleteNotification(int notificationId);
    Task<List<NotificationDto>> GetAllNotifications(Guid me);
    // Task<bool> RespondToNotification(int notificationId, Guid responderId, bool accepted);
}
public class NotificationsService : INotificationsService
{
    private readonly IDbContextFactory<ApplicationDbContext> dbContextFactory;
    private readonly IHubContext<NotificationHub> hubContext;
    private readonly ILogger<NotificationsService> logger;
    private readonly ICurrentUserService _currentUserService;

    public NotificationsService(IDbContextFactory<ApplicationDbContext> dbContextFactory,
    IHubContext<NotificationHub> hubContext, ILogger<NotificationsService> logger, ICurrentUserService currentUserService)
    {
        this.dbContextFactory = dbContextFactory;
        this.hubContext = hubContext;
        this.logger = logger;
        _currentUserService = currentUserService;
    }
    public async Task<List<NotificationDto>> GetAllNotifications(Guid me)
    {
        var currentUserId = await _currentUserService.GetUserIdAsync();
        if (currentUserId is null)
            throw new UnauthorizedAccessException("An authenticated user is required.");

        await using var db = await dbContextFactory.CreateDbContextAsync();

        return await db.Notifications
            .AsNoTracking()
            .Where(notification => notification.UserId == currentUserId.Value)
            .OrderByDescending(notification => notification.CreatedAt)
            .Select(notification => new NotificationDto
            {
                Id = notification.Id,
                IsRead = notification.IsRead,
                Kind = notification.Kind,
                Accepted = notification.Accepted,
                CreatedAt = notification.CreatedAt,
                PostId = notification.PostId,
                UserId = notification.UserId,
                SenderId = notification.SenderId,
                SenderUsername = notification.SenderUsername
            })
            .ToListAsync();
    }


    public async Task CreateNotification(Guid sender, Guid? postId, Guid receiver, NotificationType type, bool? accepted)
    {
        var currentUserId = await _currentUserService.GetUserIdAsync();
        if (currentUserId is null)
            throw new UnauthorizedAccessException("An authenticated user is required.");

        var createdAt = DateTime.UtcNow;
        var notification = new Notification
        {
            Kind = type,
            Accepted = accepted,
            UserId = receiver,
            SenderId = currentUserId.Value,
            PostId = postId,
            CreatedAt = createdAt
        };

        await using var db = await dbContextFactory.CreateDbContextAsync();

        notification.SenderUsername = await db.Users.Where(u => u.Id == currentUserId.Value).Select(u => u.Username).FirstOrDefaultAsync();

        await db.Notifications.AddAsync(notification);
        await db.SaveChangesAsync();

        var notificationDto = new NotificationDto
        {
            UserId = receiver,
            Accepted = notification.Accepted,
            SenderId = currentUserId.Value,
            SenderUsername = notification.SenderUsername,
            PostId = postId,
            CreatedAt = createdAt,
            Kind = type
        };
        try
        {
            await hubContext.Clients.User(receiver.ToString()).SendAsync("ReceiveNotification", notificationDto);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Произошел сбой при отправлке уведомления в SignalR");
        }

    }
    public async Task DeleteNotification(int notificationId)
    {
        var currentUserId = await _currentUserService.GetUserIdAsync();
        if (currentUserId is null)
            throw new UnauthorizedAccessException("An authenticated user is required.");

        await using var db = await dbContextFactory.CreateDbContextAsync();
        var notification = await db.Notifications
            .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == currentUserId.Value);
        if (notification is null) return;
        db.Notifications.Remove(notification);
        await db.SaveChangesAsync();
    }
}
// public async Task<bool> RespondToNotification(int notificationId, Guid responderId, bool accepted)
// {
//     await using var db = await dbContextFactory.CreateDbContextAsync();
//     var notification = await db.Notifications
//         .FirstOrDefaultAsync(item => item.Id == notificationId);

//     if (notification is null || notification.UserId != responderId ||
//         notification.Kind != NotificationType.Reply || notification.Accepted.HasValue)
//     {
//         logger.LogWarning(
//             "User {ResponderId} cannot respond to notification {NotificationId}",
//             responderId,
//             notificationId);
//         return false;
//     }
//     notification.Accepted = accepted;
//     await db.SaveChangesAsync();

//     logger.LogInformation(
//         "User {ResponderId} {Decision} notification {NotificationId}",
//         responderId,
//         accepted ? "accepted" : "rejected",
//         notificationId);
//     return true;
// }
