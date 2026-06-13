public interface IPostService
{
    Task CreatePostAsync(string text, Guid userId); // дописать dto на проверку гостя для черновика
    Task<PagedResponse<ViewPostDto>> GetAllPosts(int PageNumber, int PageSize, Guid? userId = null);
    // Task<ViewPostDto> EditPostAsync(Guid postId, string text, Guid userId);
    public Task DeletePost(Guid postId, Guid userId);
    public Task<ViewPostDto> EditPost(Guid postId, Guid userId, ViewPostDto editPost);
}
public class PostService : IPostService
{
    private readonly ILogger<PostService> _logger;
    private readonly IDbContextFactory<ApplicationDbContext> dbContextFactory;

    public PostService(IDbContextFactory<ApplicationDbContext> dbContextFactory, ILogger<PostService> logger)
    {
        this.dbContextFactory = dbContextFactory;
        _logger = logger;
    }
    public async Task CreatePostAsync(string text, Guid userId)
    {
_logger.LogWarning("Зашли в метода создания поста");
        var post = new Post(text, userId, true);
        using var dbcontext = await dbContextFactory.CreateDbContextAsync();
        await dbcontext.Posts.AddAsync(post);
        System.Console.WriteLine(userId);
        _logger.LogWarning($"теперь создаем пост в бд: {post.Text}");
        await dbcontext.SaveChangesAsync();
    }

    public async Task<PagedResponse<ViewPostDto>> GetAllPosts(int PageNumber, int PageSize, Guid? userId = null)
    {
        using var dbcontext = await dbContextFactory.CreateDbContextAsync();
        var query = dbcontext.Posts
                .Where(p => p.IsPublished == true) //исключать черновики
                .OrderByDescending(p => p.CreatedAt)
                .Include(p => p.User)
                .Select(p => new ViewPostDto
                {
                    UserId = p.UserId,
                    PostId = p.Id,
                    Text = p.Text,
                    Title = p.Title,
                    Username = p.User.Username,
                    CreatedAt = p.CreatedAt,
                    // IsMyPost = p.UserId == userId,
                    // LikesCount = p.Likes.Count / если IsMyPost == true то отображать количество лайков
                })
                .Skip((PageNumber - 1) * PageSize)
                .Take(PageSize);

 var post = await query.ToListAsync(); // Для EF Core принудительно выкачиваем в List
                var TotalCount = dbcontext.Posts.Count();
                // System.Console.WriteLine("количество постов" + post.Count);
 return new PagedResponse<ViewPostDto>
        {
            Items = post,
            Meta = new MetaData
            {
                PageNumber = PageNumber,
                PageSize = PageSize
            }
        };


    }
    public async Task DeletePost(Guid postId, Guid meId)
    {
        using var dbcontext = await dbContextFactory.CreateDbContextAsync();
        var post = dbcontext.Posts.FirstOrDefault(p => p.Id == postId && p.UserId == meId);
        if (post == null)
        {
            throw new Exception("Post not found");
        }
        dbcontext.Remove(post);
        dbcontext.SaveChanges();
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