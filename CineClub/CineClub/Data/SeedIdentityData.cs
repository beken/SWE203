using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace CineClub.Data;

public static class SeedIdentityData
{
    private const string adminUser = "Admin";
    private const string adminPassword = "AdminPassword123!";
    private const string regularUser = "User";
    private const string regularPassword = "UserPassword123!";

    private const string adminRole = "Admin";
    private const string userRole = "User";

    public static void EnsurePopulated(IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<IdentityUser>>();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        // Create roles
        if (!roleManager.RoleExistsAsync(adminRole).Result)
            roleManager.CreateAsync(new IdentityRole(adminRole)).Wait();

        if (!roleManager.RoleExistsAsync(userRole).Result)
            roleManager.CreateAsync(new IdentityRole(userRole)).Wait();

        // Create Admin
        var admin = userManager.FindByNameAsync(adminUser).Result;

        if (admin == null)
        {
            admin = new IdentityUser
            {
                UserName = adminUser,
                Email = "admin@cineclub.com",
                EmailConfirmed = true
            };

            var result = userManager.CreateAsync(admin, adminPassword).Result;

            if (result.Succeeded)
                userManager.AddToRoleAsync(admin, adminRole).Wait();
        }

        // Create regular User
        var user = userManager.FindByNameAsync(regularUser).Result;

        if (user == null)
        {
            user = new IdentityUser
            {
                UserName = regularUser,
                Email = "user@cineclub.com",
                EmailConfirmed = true
            };

            var result = userManager.CreateAsync(user, regularPassword).Result;

            if (result.Succeeded)
                userManager.AddToRoleAsync(user, userRole).Wait();
        }
    }
}