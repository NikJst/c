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
    private readonly ICurrentUserService _currentUserService;
    public BookmarkService(ILogger<BookmarkService> logger, INotificationsService notificationsService, IDbContextFactory<ApplicationDbContext> dbContextFactory, ApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _logger = logger;
        _context = context;
        _dbContextFactory = dbContextFactory;
        _notificationsService = notificationsService;
        _currentUserService = currentUserService;
    }
    public async Task<bool> TogglyBookmark(Guid userId, Guid postId)
    {
        var currentUserId = await _currentUserService.GetUserIdAsync();
        if (currentUserId is null)
            throw new UnauthorizedAccessException("An authenticated user is required.");

        var _context = _dbContextFactory.CreateDbContext();
        var bookmark = await _context.Bookmarks.FirstOrDefaultAsync(l => l.UserId == currentUserId.Value && l.PostId == postId);

        if (bookmark != null)
        {

            _logger.LogInformation($"Закладка уже существует");
            _context.Bookmarks.Remove(bookmark);
            _logger.LogInformation("Удаляем");
            await _context.SaveChangesAsync();// сохраняем изменения в базе данных
            return true;
        }
        else
        {
            var setbook = new Bookmark(currentUserId.Value, postId);
            await _context.Bookmarks.AddAsync(setbook);
            await _context.SaveChangesAsync();// сохраняем изменения в базе данных
        }
        _ = Task.Run(async () =>
        {
            var receiverId = await _context.Posts.Where(post => post.Id == postId).Select(post => post.UserId).FirstAsync();
            try
            {
                await _notificationsService.CreateNotification(currentUserId.Value, postId, receiverId, NotificationType.Bookmark, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Произошел сбой при отправлке уведомления в сервис уведомлений");
            }
        });
        return false;
    }
    public async Task<bool> IsBookmarkedByUser(Guid userId, Guid postId)
    {
        var currentUserId = await _currentUserService.GetUserIdAsync();
        if (currentUserId is null)
            throw new UnauthorizedAccessException("An authenticated user is required.");

        var _context = _dbContextFactory.CreateDbContext();
        var bookmark = await _context.Bookmarks.AnyAsync(l => l.UserId == currentUserId.Value && l.PostId == postId);
        _logger.LogInformation($"Пост {postId} содержит закладку: {bookmark}");
        return bookmark;
    }

}