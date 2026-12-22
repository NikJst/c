
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.AspNetCore.SignalR;
public class OnlineCircuitHandler : CircuitHandler
{
    private readonly ILogger<OnlineCircuitHandler> logger;
    public AuthenticationStateProvider authenticationStateProvider;
    public OnlineUsers onlineUsers;
    public OnlineCircuitHandler(ILogger<OnlineCircuitHandler> logger, OnlineUsers onlineUsers, AuthenticationStateProvider authenticationStateProvider)
    {
        this.logger = logger;
        this.onlineUsers = onlineUsers;
        this.authenticationStateProvider = authenticationStateProvider;

    }

    public override async Task OnConnectionUpAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        // твоя логика
        logger.LogInformation("Circuit connected!");

        var authState = await authenticationStateProvider.GetAuthenticationStateAsync();
        var user = authState.User;

        if (user.Identity is { IsAuthenticated: true })
        {
            var userIdString = user.FindFirst(c => c.Type == System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdString, out var userId) || userId == Guid.Empty)
            {
                logger.LogWarning("Authenticated user has an invalid NameIdentifier claim.");
                return;
            }

            try
            {
                await onlineUsers.Add(circuit.Id, userId.ToString());
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to add authenticated user to online users.");
            }
            ///////
            foreach (var claim in user.Claims)
            {
                // Console.WriteLine("Получили claims в CIRCUIT");
                // Console.WriteLine($"{claim.Type}: {claim.Value}");
            }
        }
    }
    public override Task OnConnectionDownAsync(
     Circuit circuit,
     CancellationToken cancellationToken)
    {
        // логика
        onlineUsers.Remove(circuit.Id);
        return Task.CompletedTask;
    }
}