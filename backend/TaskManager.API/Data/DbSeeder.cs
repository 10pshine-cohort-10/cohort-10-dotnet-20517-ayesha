using System.Transactions;
using Microsoft.AspNetCore.Identity;
using TaskManager.API.Models;

namespace TaskManager.API.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var config = services.GetRequiredService<IConfiguration>();

        foreach (var role in new[] { "Admin", "User" })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var adminEmail = config["AdminSeed:Email"];
        var adminPassword = config["AdminSeed:Password"];

        if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
            return;

        var existing = await userManager.FindByEmailAsync(adminEmail);

        if (existing != null)
        {
            if (!await userManager.IsInRoleAsync(existing, "Admin"))
            {
                throw new InvalidOperationException(
                    "Admin seed email exists without the Admin role.");
            }
            return;
        }

        var admin = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FullName = "Admin"
        };

        using var transaction = new TransactionScope(
            TransactionScopeAsyncFlowOption.Enabled);

        var created = await userManager.CreateAsync(admin, adminPassword);
        if (!created.Succeeded)
            throw new InvalidOperationException("Admin account creation failed.");

        var roled = await userManager.AddToRoleAsync(admin, "Admin");
        if (!roled.Succeeded)
            throw new InvalidOperationException("Admin role assignment failed.");

        transaction.Complete();
    }
}