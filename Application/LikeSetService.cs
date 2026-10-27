using Microsoft.AspNetCore.SignalR;

public interface ILikeService
{
    Task TogglyLike(Guid me, Guid postId, Guid user);
    // Task RemoveLikePost(Guid userId, Guid postId);
    Task<int> GetLikeCount(Guid postId);
    Task<bool> IsLikedByUser(Guid userId, Guid postId);
}
// переписать этот стыд. потом  
public class LikeService : ILikeService
{
    private readonly ILogger<LikeService> _logger;
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly IDbContextFactory<ApplicationDbContext> dbContextFactory;
    private readonly INotificationsService _notificationsService;
    public LikeService(ILogger<LikeService> logger, INotificationsService notificationsService, IDbContextFactory<ApplicationDbContext> dbContextFactory, IHubContext<NotificationHub> hubContext)
    {
        _logger = logger;
        this.dbContextFactory = dbContextFactory;
        _hubContext = hubContext;
        _notificationsService = notificationsService;
    }



    public async Task TogglyLike(Guid userId, Guid postId, Guid user)
    {
        var _context = dbContextFactory.CreateDbContext();
        var like = await _context.Likes.FirstOrDefaultAsync(l => l.UserId == userId && l.PostId == postId);
        if (like != null)
        {
            try
            {
                _logger.LogWarning($"Лайк уже существует");
                _context.Likes.Remove(like);
                _logger.LogWarning("Удаляем");
                await _context.SaveChangesAsync();// сохраняем изменения в базе данных


            }
            catch
                    (Exception ex)
            {
                _logger.LogError(ex, "ПРОИЗОШЛ СБОЙ ПРИ ДЕМОТИРОВАНИИ Лайка");
            }
        }
        else
        {

            try
            {
                var setlike = new Like(userId, postId);
                await _context.Likes.AddAsync(setlike);
                await _context.SaveChangesAsync();// сохраняем изменения в базе данных
                _logger.LogWarning($"Пользователь {userId} создал new Like и добавил его к посту {postId}");

                await _notificationsService.CreateNotification(
                    userId,
                    postId,
                    user,
                    NotificationType.Like, null);
                System.Console.WriteLine($"ОТПРАВИЛИ УВЕДОМЛЕНИЕ: \n{userId}\n{user}");
                // await _hubContext.Clients.User(user.ToString()).SendAsync("ReceiveNotification", "Вам поставили лайк");
            }
            catch
                    (Exception ex)
            {
                //войдие в аккаунт
                _logger.LogError(ex, "ПРОИЗОШЛ СБОЙ ПРИ ПОСТАНВКЕ Лайка");
            }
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