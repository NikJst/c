using Microsoft.AspNetCore.Components;

public interface IPostService
{
    Task CreatePostAsync(string text, Guid userId); // дописать dto на проверку гостя для черновика
    Task<List<ViewPostDto>> GetAllPosts(int PageNumber, int PageSize, Guid userId);
    // Task<ViewPostDto> EditPostAsync(Guid postId, string text, Guid userId);
    public Task DeletePost(Guid postId, Guid userId);
    public Task<ViewPostDto> EditPost(Guid postId, Guid userId, ViewPostDto editPost);
}
public class PostService : IPostService
{
    private readonly ILogger<PostService> _logger;
    private readonly IHighlightService _highlightService;
    private readonly IDbContextFactory<ApplicationDbContext> dbContextFactory;

    public PostService(IDbContextFactory<ApplicationDbContext> dbContextFactory, ILogger<PostService> logger, IHighlightService highlightService)
    {
        this.dbContextFactory = dbContextFactory;
        _logger = logger;
        _highlightService = highlightService;
    }
    public async Task CreatePostAsync(string text, Guid userId)
    {
        _logger.LogWarning("Зашли в метод создания поста");
        System.Console.WriteLine($"UserID: {userId}");
        var post = new Post(text, userId, true)
        {
            CreatedAt = DateTime.UtcNow
        };
        using var dbcontext = await dbContextFactory.CreateDbContextAsync();
        await dbcontext.Posts.AddAsync(post);
        _logger.LogWarning($"теперь создаем пост в бд: {post.Text}");
        await dbcontext.SaveChangesAsync();
    }

    public async Task<List<ViewPostDto>> GetAllPosts(int PageNumber, int PageSize, Guid userId)
    {
        using var dbcontext = await dbContextFactory.CreateDbContextAsync();
        var query = dbcontext.Posts
                .Where(p => p.IsPublished == true) //исключать черновики
                .OrderByDescending(p => p.CreatedAt)
                .Include(p => p.User)
                .Include(p => p.Likes)
                .Select(p => new ViewPostDto
                {
                    UserId = p.UserId,
                    PostId = p.Id,
                    Text = p.Text,
                    Title = p.Title,
                    Username = p.User.Username,
                    CreatedAt = p.CreatedAt,
                    LikesCount = p.Likes.Count
                })
                .Skip((PageNumber - 1) * PageSize)
                .Take(PageSize);
        var posts = await query.ToListAsync();

        var postIds = posts.Select(item => item.PostId).ToList();
        // var highlights = await dbcontext.Highlights.Where(h => postIds.Contains(h.PostId)).ToListAsync();
        // . Одним запросом забираем данные и сразу группируем их в словарь в памяти
        var highlightsLookup = (await dbcontext.Highlights
        .Where(h => postIds.Contains(h.PostId))
        .ToListAsync())
        .ToLookup(h => h.PostId, h => h); // Ключ — PostId, Значение — коллекция хайлайтов

        var updatedPosts = await _highlightService.Get(highlightsLookup, posts, userId);

        return updatedPosts;
    }
    public async Task DeletePost(Guid postId, Guid meId)
    {
        using var dbcontext = dbContextFactory.CreateDbContext();
        var post = dbcontext.Posts.FirstOrDefault(p => p.Id == postId && p.UserId == meId);
        dbcontext.Remove(post);
        await dbcontext.SaveChangesAsync();
    }

    public async Task<ViewPostDto> EditPost(Guid postId, Guid userId, ViewPostDto editPost)
    {
        using var dbcontext = await dbContextFactory.CreateDbContextAsync();
        var post = await dbcontext.Posts
        .FirstOrDefaultAsync(p => p.Id == postId && p.UserId == userId);

        post.Text = editPost.Text;
        post.Title = editPost.Title;
        dbcontext.Posts.Update(post);
        dbcontext.SaveChanges();

        return new ViewPostDto
        {
            PostId = post.Id,
            Text = editPost.Text,
            Title = editPost.Title,
            Username = post.User.Username,
            CreatedAt = post.CreatedAt,
            LikesCount = post.Likes.Count
        };
    }
}