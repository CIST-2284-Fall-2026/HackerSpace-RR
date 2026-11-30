using Microsoft.AspNetCore.Components.Authorization;

namespace SharedComponents;

public static class EditAccess
{
    public static async Task<bool> CanEditAsync(AuthenticationStateProvider authentication)
    {
        var user = (await authentication.GetAuthenticationStateAsync()).User;
        return user.IsInRole("Admin") || user.IsInRole("Editors");
    }
}
