using Moq;

namespace BlazorServerUnitTests;

using MyApp.Core.Security;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

public class ChatTest
{
    private readonly ChatService chatService;

    public ChatTest()
    {
        var mockFactory = new Mock<IDbContextFactory<ApplicationDbContext>>();
        var mockLogger = new Mock<ILogger<ChatService>>();
        var mockChatHub = new Mock<IHubContext<ChatHub>>();

        var userId = Guid.Empty;
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) };
        var user = new System.Security.Claims.ClaimsPrincipal(new ClaimsIdentity(claims, "Test"));

        var authenticationStateProvider = new Mock<AuthenticationStateProvider>();
        authenticationStateProvider.Setup(x => x.GetAuthenticationStateAsync()).ReturnsAsync(new AuthenticationState(user));

        chatService = new ChatService(mockFactory.Object, mockLogger.Object, mockChatHub.Object, authenticationStateProvider.Object);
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
