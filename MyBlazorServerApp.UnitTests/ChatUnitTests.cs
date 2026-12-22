using Moq;

namespace BlazorServerUnitTests;

using MyApp.Core.Security;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;

public class ChatTest
{
    private readonly ChatService chatService;

    public ChatTest()
    {
        chatService = CreateChatService(null);
    }

    private static ChatService CreateChatService(Guid? userId)
    {
        var mockFactory = new Mock<IDbContextFactory<ApplicationDbContext>>();
        var mockLogger = new Mock<ILogger<ChatService>>();
        var mockChatHub = new Mock<IHubContext<ChatHub>>();
        var currentUserService = new Mock<ICurrentUserService>();
        currentUserService.Setup(x => x.GetUserIdAsync()).ReturnsAsync(userId);
        return new ChatService(mockFactory.Object, mockLogger.Object, mockChatHub.Object, currentUserService.Object);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public async Task SendMessageAsync_InvalidUserId_ReturnsError(string? userId)
    {
        var parsedUserId = Guid.TryParse(userId, out var id) && id != Guid.Empty ? id : (Guid?)null;
        var service = CreateChatService(parsedUserId);
        var message = new MessageItem(Guid.NewGuid(), "valid message", Guid.NewGuid());

        var (sentMessage, error) = await service.SendMessageAsync(message);

        Assert.Null(sentMessage);
        Assert.Equal("не удалось получить userid", error);
    }

    //GenerateMessageItem.GetTestGuid передаст только строку "GetTestGuid" а не тип класса. 
    // без именовного папаметра MemberType фреймворк будет искать свойство GetTestGuid в текущем классе
    //typeof(GenerateMessageItem)  явно задает класс - владелец
    [Theory]
    [MemberData(nameof(GenerateMessageItem.GetTestGuid), MemberType = typeof(GenerateMessageItem))]
    // в реальном проекте userid проверяется на уровне authenticationStateProvider
    public async Task SendMassage_InvalidMessageData_Reject(Guid senderId, Guid guid, string message, long lon)
    {

        //ACT
        // (ChatMessage? ms, string? error) = await chatService.SendMessageAsync(new MessageItem());
        // (ChatMessage? ms, string? error) = await chatService.SendMessageAsync(senderId, guid, message, lon);
        // Assert.NotNull(error);
    }

}
