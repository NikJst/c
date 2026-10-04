using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using NpgsqlTypes;

namespace MyBlazorServerApp;

public class Post
{
    public Post(string text, Guid userId, bool isPublished, string? title = null)
    {
        Text = text ?? throw new ArgumentNullException(nameof(text));
        UserId = userId;
        Title = title;
        IsPublished = isPublished;
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;

    }
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; private set; }
    // [Required]
    public string Text { get; set; } = string.Empty;
    public string? Title { get; set; } = null;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    // [Required]
    public bool IsPublished { get; set; } // true = видимо всем, false = черновик

    public List<Like> Likes { get; private set; } = [];
    public List<Bookmark> Bookmarks { get; private set; } = [];
    public User User { get; set; } = null!; // с virtual проблема N+1
    public List<Highlight> Highlights { get; private set; } = [];
}