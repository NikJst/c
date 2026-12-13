public sealed class ChatRoomItem
{
    public Guid Id { get; set; }
    public string PeerName { get; set; }
    public string Status { get; set; }
    public List<MessageItem> Messages { get; set; }
    public string LastMessage { get; set; }
    public DateTimeOffset? LastMessageTime { get; set; }
    public bool IsSystem { get; set; }
}
public record MessageItem(string SenderId, string Content, DateTime SentAt);