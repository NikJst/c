public class ChatMessage
{
    public long Id { get; set; }
    public Guid RoomId { get; set; }
    public Guid SenderId { get; set; }
    public User Sender { get; set; } = default!;
    public string Content { get; set; } = default!;
    public DateTimeOffset SentAt { get; set; }
    public long? ReplyToMessageId { get; set; }
    public DateTimeOffset? EditedAt { get; set; }
}