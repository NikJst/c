using System.Runtime.CompilerServices;
using System.ComponentModel.DataAnnotations;

namespace MyBlazorServerApp;
// [Table("users", Schema = "public")]
public class User
{
    public User(string? username) //контруктор дефолтный
    {
        Username = username;
        CreatedAt = DateTime.Now;
    }

    public string? Login { get; set; }
    // Храним только хеш, строка будет длинной
    public string? PasswordHash { get; set; }
    public string? Role { get; set; } = null;
    public string? Name { get; set; }
    public string? Username { get; set; }
    // public string? AvatarUrl { get; set; }
    [StringLength(200)]
    public string? Header { get; set; }
    // public string? Location { get; set; }
    public string? Description { get; set; }
    // остальное -->
    [Range(1, 60)]
    public int? Age { get; set; }
    public string? Interests { get; set; }
    public bool IsGuest { get; set; }
    public Guid Id { get; set; } = Guid.NewGuid();
    public int PostCount { get; set; }
    public int LikeCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<Post> Posts { get; private set; } = []; // навигация к Post 
    public List<Like> Likes { get; private set; } = []; // навигация к Like
    public List<Bookmark> Bookmarks { get; private set; } = []; // навигация к Bookmark
    public ICollection<Notification> ReceivedNotifications { get; set; } = new List<Notification>();

    // Коллекция для уведомлений, которые этот пользователь СТАРТОВАЛ (как автор/актер)
    public ICollection<Notification> CreatedNotifications { get; set; } = new List<Notification>();
    public List<Highlight> Highlights { get; private set; } = [];
    public ICollection<ChatMessage> SentChatMessages { get; set; } = [];
}
