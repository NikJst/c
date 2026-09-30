using Microsoft.AspNetCore.SignalR;
public class NotificationsService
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

    public async Task CreateLikeNotificationAsync(Guid actorId, Guid postId)
    {
        var _db = dbContextFactory.CreateDbContext();
        var post = await _db.Posts.FirstAsync(x => x.Id == postId);

        var notification = new MyBlazorServerApp.Notification
        {
            UserId = post.UserId,
            ActorId = actorId,
            PostId = postId,
            CreatedAt = DateTime.UtcNow
        };

        var db = dbContextFactory.CreateDbContext();
        db.Notifications.Add(notification);
        await db.SaveChangesAsync();
        logger.LogInformation("Notification created in db");

        await hubContext.Clients.User(post.UserId.ToString()).SendAsync(
                "ReceiveNotification", //отправляем сообщение клиенту 
                notification);//заменить на dto
        logger.LogInformation("Notification created for user: {UserId}", post.UserId);


    }
}