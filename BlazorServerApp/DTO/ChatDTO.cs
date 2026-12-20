using System.ComponentModel.DataAnnotations;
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
public record MessageItem(Guid roomId, string message, Guid userId)
{
    [Required(ErrorMessage = "Поле обязательно для заполнения")]
    public Guid RoomId { get; set; } = roomId;

    [Required(ErrorMessage = "Поле обязательно для заполнения")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "От 1 до 200 символов")]
    public string Message { get; set; } = message;

    [Required(ErrorMessage = "Поле обязательно для заполнения")]
    public Guid UserId { get; set; } = userId;
    public DateTime SentAt { get; set; }

};