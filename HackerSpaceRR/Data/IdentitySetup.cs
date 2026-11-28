using Microsoft.AspNetCore.Identity;

namespace HackerSpaceRR.Data;

internal static class IdentitySetup
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var name in new[] { "Admin", "Editors", "Evaluators" })
        {
            if (!await roles.RoleExistsAsync(name))
                Check(await roles.CreateAsync(new IdentityRole(name)));
        }

        var email = configuration["SeedAdmin:Email"];
        var password = configuration["SeedAdmin:Password"];
        if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(password))
            return;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("Set both SeedAdmin:Email and SeedAdmin:Password.");

        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        var admin = await users.FindByEmailAsync(email);
        if (admin is null)
        {
            admin = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
            Check(await users.CreateAsync(admin, password));
        }
        else
        {
            if (await users.IsInRoleAsync(admin, "Admin"))
                return;

            if (!await users.CheckPasswordAsync(admin, password))
                throw new InvalidOperationException("The configured admin email belongs to an existing account. Verify its password before assigning the Admin role.");

            admin.EmailConfirmed = true;
            Check(await users.UpdateAsync(admin));
        }

        Check(await users.AddToRoleAsync(admin, "Admin"));
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(" ", result.Errors.Select(error => error.Description)));
    }
}
