using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
public class ChatHub : Hub
{

    // Пользователь заходит в комнату
    public async Task JoinRoom(string roomId)
    {
        System.Console.WriteLine("// Пользователь заходит в комнату");
        await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
        var userName = Context.User?.Identity?.Name ?? "Пользователь";
        await Clients.OthersInGroup(roomId).SendAsync("UserJoinedRoom", userName);
    }

    // Пользователь покидает комнату
    public async Task LeaveRoom(string roomId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomId);
        var userName = Context.User?.Identity?.Name ?? "Пользователь";
        await Clients.OthersInGroup(roomId).SendAsync("UserJoinedRoom", userName);//для рассылки в команту 
        await Clients.Group(roomId).SendAsync("UserLeftRoom", userName);
    }

    // Отправка сообщения только участникам конкретной комнаты
    public async Task SendMessageToRoom(ChatMessage message)
    {
        System.Console.WriteLine("// Пользователь отправил сообщение ");
        await Clients.OthersInGroup(message.RoomId.ToString()).SendAsync("ReceiveMsg", message);
    }

}