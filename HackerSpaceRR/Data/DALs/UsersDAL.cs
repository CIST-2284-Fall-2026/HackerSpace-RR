using System.Security.Claims;
using Common.DTOs;
using Common.Interfaces;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HackerSpaceRR.Data.DALs;

public sealed class UsersDAL(
    IServiceScopeFactory scopes,
    AuthenticationStateProvider authentication) : IUsersDAL
{
    public async Task<List<UserDto>> GetAllUsersAsync()
    {
        await RequireAdminAsync();
        await using var scope = scopes.CreateAsyncScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleNames = await GetRoleNamesAsync(scope.ServiceProvider);
        var accounts = await users.Users.OrderBy(user => user.Email).ToListAsync();
        var result = new List<UserDto>();

        foreach (var account in accounts)
            result.Add(await ToDtoAsync(users, account, roleNames));

        return result;
    }

    public async Task<UserDto?> GetUserByIdAsync(string userId)
    {
        await RequireAdminAsync();
        await using var scope = scopes.CreateAsyncScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var account = await users.FindByIdAsync(userId);
        if (account is null)
            return null;

        return await ToDtoAsync(users, account, await GetRoleNamesAsync(scope.ServiceProvider));
    }

    public async Task<UserDto> CreateNewUserAsync()
    {
        await RequireAdminAsync();
        await using var scope = scopes.CreateAsyncScope();
        var roleNames = await GetRoleNamesAsync(scope.ServiceProvider);
        return new UserDto
        {
            RoleSelections = roleNames.Select(name => new RoleSelection { RoleName = name }).ToList()
        };
    }

    public Task AddUserAsync(UserDto userDto) => SaveAsync(userDto, create: true);

    public Task UpdateUserAsync(UserDto userDto) => SaveAsync(userDto, create: false);

    private async Task SaveAsync(UserDto dto, bool create)
    {
        var actor = await RequireAdminAsync();
        var email = dto.Email.Trim();

        if (dto.Password != dto.ConfirmPassword)
            throw new InvalidOperationException("Passwords must match.");
        if (create && string.IsNullOrWhiteSpace(dto.Password))
            throw new InvalidOperationException("Enter a password for the new account.");

        await using var scope = scopes.CreateAsyncScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await using var transaction = await db.Database.BeginTransactionAsync();

        var selected = dto.RoleSelections.Where(role => role.IsSelected)
            .Select(role => role.RoleName).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        var roleNames = await GetRoleNamesAsync(scope.ServiceProvider);
        if (selected.Except(roleNames, StringComparer.OrdinalIgnoreCase).Any())
            throw new InvalidOperationException("One of the selected roles no longer exists.");

        if (!create && users.GetUserId(actor) == dto.Id &&
            (!selected.Contains("Admin", StringComparer.OrdinalIgnoreCase) || !dto.EmailConfirmed))
        {
            throw new InvalidOperationException("Keep your own admin account confirmed and assigned to the Admin role.");
        }

        var user = create
            ? new ApplicationUser()
            : await users.FindByIdAsync(dto.Id)
                ?? throw new InvalidOperationException("The user no longer exists.");

        user.UserName = email;
        user.Email = email;
        user.EmailConfirmed = dto.EmailConfirmed;

        if (create)
        {
            Check(await users.CreateAsync(user, dto.Password));
        }
        else
        {
            Check(await users.UpdateAsync(user));
            if (dto.Password.Length > 0)
            {
                var token = await users.GeneratePasswordResetTokenAsync(user);
                Check(await users.ResetPasswordAsync(user, token, dto.Password));
            }
        }

        var current = await users.GetRolesAsync(user);
        var added = selected.Except(current, StringComparer.OrdinalIgnoreCase).ToArray();
        var removed = current.Except(selected, StringComparer.OrdinalIgnoreCase).ToArray();
        if (added.Length > 0)
            Check(await users.AddToRolesAsync(user, added));
        if (removed.Length > 0)
            Check(await users.RemoveFromRolesAsync(user, removed));
        if (!create && (added.Length > 0 || removed.Length > 0))
            Check(await users.UpdateSecurityStampAsync(user));

        await transaction.CommitAsync();
    }

    public async Task DeleteUserAsync(string userId)
    {
        var actor = await RequireAdminAsync();
        await using var scope = scopes.CreateAsyncScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        if (users.GetUserId(actor) == userId)
            throw new InvalidOperationException("You cannot delete your own admin account.");

        var user = await users.FindByIdAsync(userId);
        if (user is not null)
            Check(await users.DeleteAsync(user));
    }

    private async Task<ClaimsPrincipal> RequireAdminAsync()
    {
        var actor = (await authentication.GetAuthenticationStateAsync()).User;
        if (!actor.IsInRole("Admin"))
            throw new UnauthorizedAccessException("The Admin role is required.");

        await using var scope = scopes.CreateAsyncScope();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var account = await users.GetUserAsync(actor);
        if (account is null || !await users.IsInRoleAsync(account, "Admin"))
            throw new UnauthorizedAccessException("The Admin role is required.");

        return actor;
    }

    private static Task<List<string>> GetRoleNamesAsync(IServiceProvider services) =>
        services.GetRequiredService<RoleManager<IdentityRole>>().Roles
            .OrderBy(role => role.Name).Select(role => role.Name!).ToListAsync();

    private static async Task<UserDto> ToDtoAsync(
        UserManager<ApplicationUser> users, ApplicationUser user, List<string> roleNames)
    {
        var assigned = await users.GetRolesAsync(user);
        return new UserDto
        {
            Id = user.Id,
            Email = user.Email ?? "",
            EmailConfirmed = user.EmailConfirmed,
            RoleSelections = roleNames.Select(name => new RoleSelection
            {
                RoleName = name,
                IsSelected = assigned.Contains(name, StringComparer.OrdinalIgnoreCase)
            }).ToList()
        };
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(error => error.Description)));
    }
}
