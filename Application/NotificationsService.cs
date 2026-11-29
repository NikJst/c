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

    public NotificationsService(IDbContextFactory<ApplicationDbContext> dbContextFactory,
    IHubContext<NotificationHub> hubContext, ILogger<NotificationsService> logger)
    {
        this.dbContextFactory = dbContextFactory;
        this.hubContext = hubContext;
        this.logger = logger;
    }
    public async Task<List<NotificationDto>> GetAllNotifications(Guid me)
    {
        await using var db = await dbContextFactory.CreateDbContextAsync();

        return await db.Notifications
            .AsNoTracking()
            .Where(notification => notification.UserId == me)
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
        var createdAt = DateTime.UtcNow;
        var notification = new Notification
        {
            Kind = type,
            Accepted = accepted,
            UserId = receiver,
            SenderId = sender,
            PostId = postId,
            CreatedAt = createdAt
        };

        await using var db = await dbContextFactory.CreateDbContextAsync();

        notification.SenderUsername = await db.Users.Where(u => u.Id == sender).Select(u => u.Username).FirstOrDefaultAsync();

        await db.Notifications.AddAsync(notification);
        await db.SaveChangesAsync();

        var notificationDto = new NotificationDto
        {
            UserId = receiver,
            Accepted = notification.Accepted,
            SenderId = sender,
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
        await using var db = await dbContextFactory.CreateDbContextAsync();
        var notification = await db.Notifications.FirstOrDefaultAsync(n => n.Id == notificationId);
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
