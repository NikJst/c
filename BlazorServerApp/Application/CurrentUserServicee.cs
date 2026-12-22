using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

public interface ICurrentUserService
{
    Task<Guid?> GetUserIdAsync();
}
public class CurrentUserService(AuthenticationStateProvider authStateProvider) : ICurrentUserService
{
    public async Task<Guid?> GetUserIdAsync()
    {
        var state = await authStateProvider.GetAuthenticationStateAsync();
        if (state.User.Identity?.IsAuthenticated != true)
        {
            return null;
        }

        var idClaim = state.User.FindFirstValue(ClaimTypes.NameIdentifier);

        return Guid.TryParse(idClaim, out var id) && id != Guid.Empty ? id : null;
    }
}