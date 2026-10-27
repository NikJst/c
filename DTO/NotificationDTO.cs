using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Components;
public class NotificationDto
{
    public int Id { get; set; }
    public bool IsRead { get; set; }
    public NotificationType Kind { get; set; }
    public bool? Accepted { get; set; }
    public string SenderUsername { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid PostId { get; set; } //уведомление связанное с постом
    public Guid UserId { get; set; } //получатель
    public Guid SenderId { get; set; } //отправитель

}