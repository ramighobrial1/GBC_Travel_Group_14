using Microsoft.AspNetCore.Identity;

namespace GBC_Travel_Group_48.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        foreach (var role in new[] { "Admin", "Traveller" })
            if (!await roles.RoleExistsAsync(role))
                await roles.CreateAsync(new IdentityRole(role));

        const string email = "admin@gbctravel.ca";
        if (await users.FindByEmailAsync(email) != null) return;

        var admin = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
        var result = await users.CreateAsync(admin, "Admin123!");
        if (!result.Succeeded) return;
        await users.RemoveFromRoleAsync(admin, "Traveller");
        await users.AddToRoleAsync(admin, "Admin");
    }
}
