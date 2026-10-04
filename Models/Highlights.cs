using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyBlazorServerApp;

public class Highlight
{
    public Highlight(Guid userId, Guid postId)
    {
        UserId = userId;
        PostId = postId;
    }
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid UserId { get; private set; }
    public Guid PostId { get; private set; }
    public int StartIndex { get; set; }
    public int Length { get; set; }

    public User? User { get; set; }  // навигация к User
    public Post? Post { get; set; }  // навигация к Post
}