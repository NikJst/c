public class ChatRoom
{
    public Guid Id { get; set; }
    public Guid OneUserId { get; set; }
    public Guid TwoUserId { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public ICollection<ChatMessage> Messages { get; set; } = [];
    public User User1 { get; set; } = default!;
    public User User2 { get; set; } = default!;
}