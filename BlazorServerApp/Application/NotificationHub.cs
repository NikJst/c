
using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;
public class NotificationHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        // Проверяем, авторизован ли пользователь
        if (Context.User?.Identity?.IsAuthenticated == true)
        {
            var userId = Context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            // System.Console.WriteLine($"пользователь найден в claims в hub {userId} ");
            if (Guid.TryParse(userId, out var parsedUserId) && parsedUserId != Guid.Empty)
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, parsedUserId.ToString());
            }
        }

        // Для анонимных пользователей просто разрешаем подключение без привязки к группам
        await base.OnConnectedAsync();
    }
}