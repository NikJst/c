using System.ComponentModel.DataAnnotations;

namespace MyBlazorServerApp;
public class Notification
{
    [Key]
    public int Id {get;set;}
    public bool IsRead {get;set;}
    public DateTime CreatedAt {get;set;}

    public Guid PostId {get;set;} //уведомление связанное с постом
    public Post? Post { get; set; }//навигация к посту
    
    public Guid UserId {get;set;} //получатель
     public User? User { get; set; }//навигация к получателю

    public Guid ActorId {get;set;} //отправитель
    public User? Actor { get; set; }  // навигация к User у отправителя
}