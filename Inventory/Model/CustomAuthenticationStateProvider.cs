using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.Authorization;

public class CustomAuthenticationStateProvider : AuthenticationStateProvider
{
    // Hardcoded credentials for demonstration ONLY
    private readonly string _hardcodedUsername = "admin";
    private readonly string _hardcodedPassword = "1234";

    public async Task MarkUserAsAuthenticated(string username, string password)
    {
        var authenticatedUser = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, username) }, "customAuth"));
        var authState = Task.FromResult(new AuthenticationState(authenticatedUser));
        NotifyAuthenticationStateChanged(authState);
    }

    public void MarkUserAsLoggedOut()
    {
        var anonymousUser = new ClaimsPrincipal(new ClaimsIdentity());
        var authState = Task.FromResult(new AuthenticationState(anonymousUser));
        NotifyAuthenticationStateChanged(authState);
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        // In a real application, you'd check a cookie, token, or session here.
        // For a simple hardcoded example, you'd need a way to persist the login state, 
        // perhaps using a simple state service or a cookie, which is beyond this basic example's scope.
        // This basic example assumes state is handled by other methods when the user logs in/out.
        var anonymousUser = new ClaimsPrincipal(new ClaimsIdentity());
        return Task.FromResult(new AuthenticationState(anonymousUser));
    }
}
