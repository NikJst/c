using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
public interface IBookmarkService
{
    Task<bool> TogglyBookmark(Guid userId, Guid postId);
    Task<bool> IsBookmarkedByUser(Guid userId, Guid postId);
}

public class BookmarkService : IBookmarkService
{
    private readonly INotificationsService _notificationsService;
    private readonly ILogger<BookmarkService> _logger;
    private readonly ApplicationDbContext _context;
    private readonly IDbContextFactory<ApplicationDbContext> _dbContextFactory;
    public BookmarkService(ILogger<BookmarkService> logger, INotificationsService notificationsService, IDbContextFactory<ApplicationDbContext> dbContextFactory, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
        _dbContextFactory = dbContextFactory;
        _notificationsService = notificationsService;
    }
    public async Task<bool> TogglyBookmark(Guid userId, Guid postId)
    {
        var _context = _dbContextFactory.CreateDbContext();
        var bookmark = await _context.Bookmarks.FirstOrDefaultAsync(l => l.UserId == userId && l.PostId == postId);

        if (bookmark != null)
        {
            try
            {
                _logger.LogInformation($"Закладка уже существует");
                _context.Bookmarks.Remove(bookmark);
                _logger.LogInformation("Удаляем");
                await _context.SaveChangesAsync();// сохраняем изменения в базе данных
                return true;

            }
            catch
                    (Exception ex)
            {
                _logger.LogError(ex, "ПРОИЗОШЛ СБОЙ ПРИ УАЛЕНИИ ЗАКЛАДКИ");
                return false;
            }
        }
        else
        {
            try
            {
                var receiverId = await _context.Posts
                    .Where(post => post.Id == postId)
                    .Select(post => post.UserId)
                    .FirstAsync();

                var setbook = new Bookmark(userId, postId);
                await _context.Bookmarks.AddAsync(setbook);
                await _context.SaveChangesAsync();// сохраняем изменения в базе данных

                await _notificationsService.CreateNotification(
                    userId,
                    postId,
                    receiverId,
                    NotificationType.Bookmark,
                    null);

                _logger.LogInformation($"Пользователь {userId} создал new Bookmark и добавил его к посту {postId}");
            }
            catch
                   (Exception ex)
            {
                //войдие в аккаунт
                _logger.LogError(ex, "ПРОИЗОШЛ СБОЙ ПРИ ПОСТАНВКЕ ЗАКЛАДКИ");
            }
        }
        return false;
    }

    //последний метод возможно стоит отделить 
    public async Task<bool> IsBookmarkedByUser(Guid userId, Guid postId)
    {
        var _context = _dbContextFactory.CreateDbContext();
        var bookmark = await _context.Bookmarks.AnyAsync(l => l.UserId == userId && l.PostId == postId);
        _logger.LogInformation($"Пост {postId} содержит закладку: {bookmark}");
        return bookmark;
    }

}