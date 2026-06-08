public interface IPostService
{
    Task<ViewPostDto> CreatePostAsync(string text, Guid userId); // дописать dto на проверку гостя для черновика
    Task<PagedResponse<ViewPostDto>> GetAllPosts(int PageNumber, int PageSize, Guid? userId = null);
    // Task<ViewPostDto> EditPostAsync(Guid postId, string text, Guid userId);
    public void DeletePost(Guid postId, Guid userId);
    public Task<ViewPostDto> EditPost(Guid postId, Guid userId, ViewPostDto editPost);
}
public class PostService : IPostService
{
    private readonly ILogger<PostService> _logger;
    private readonly ApplicationDbContext dbcontext;

    public PostService(ApplicationDbContext dbcontext, ILogger<PostService> logger)
    {
        this.dbcontext = dbcontext;
        _logger = logger;
    }
    public async Task<ViewPostDto> CreatePostAsync(string text, Guid userId)
    {
_logger.LogWarning("Зашли в метода создания поста");
        var post = new Post(text, userId, true);
        await dbcontext.Posts.AddAsync(post);
        await dbcontext.SaveChangesAsync();
        var responseDto = new ViewPostDto
        {
            PostId = post.Id,
            Title = post.Title,
            Text = post.Text,
            UserId = post.UserId,
            // Username = Username,
            LikesCount = 0,
            CreatedAt = post.CreatedAt,
            IsMyPost = true,
            IsPublished = true,
            MyLike = false,
        };
        _logger.LogWarning($"теперь создаем пост в бд с текстом: {post.Text}");
        return responseDto;
    }

    public async Task<PagedResponse<ViewPostDto>> GetAllPosts(int PageNumber, int PageSize, Guid? userId = null)
    {
        System.Console.WriteLine("зашли в getallposts");
        var post = await dbcontext.Posts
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
                .Take(PageSize)
                .ToListAsync();
                // System.Console.WriteLine(post.AsQueryable().ToString());
                System.Console.WriteLine(post.Count);
 return new PagedResponse<ViewPostDto>
        {
            Items = post,
            Meta = new MetaData
            {
                TotalCount = dbcontext.Posts.Count(),
                PageNumber = PageNumber,
                PageSize = PageSize
            }
        };


    }
    public void DeletePost(Guid postId, Guid meId)
    {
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