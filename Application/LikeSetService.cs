public interface ILikeService
{
    Task<bool> TogglyLike(Guid userId, Guid postId);
    // Task RemoveLikePost(Guid userId, Guid postId);
    Task<int> GetLikeCount(Guid postId);
    Task<bool> IsLikedByUser(Guid userId, Guid postId);
}
// переписать этот стыд. потом  
public class LikeService : ILikeService
{
    private readonly ILogger<LikeService> _logger;
    private readonly IDbContextFactory<ApplicationDbContext> dbContextFactory;
    public LikeService(ILogger<LikeService> logger, IDbContextFactory<ApplicationDbContext> dbContextFactory)
    {
        _logger = logger;
        this.dbContextFactory = dbContextFactory;
    }



    public async Task<bool> TogglyLike(Guid userId, Guid postId)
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
                return true;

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
            }
            catch
                    (Exception ex)
            {
                //войдие в аккаунт
                _logger.LogError(ex, "ПРОИЗОШЛ СБОЙ ПРИ ПОСТАНВКЕ Лайка");
            }
        }
        return false;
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