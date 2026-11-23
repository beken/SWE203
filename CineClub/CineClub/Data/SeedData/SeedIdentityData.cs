using System.Text.Json;
using Microsoft.AspNetCore.Identity;

namespace CineClub.Data;

public static class SeedIdentityData
{
    private const string adminUser = "Admin";
    private const string adminPassword = "AdminPassword123!";
    private const string regularUser = "User";
    private const string regularPassword = "UserPassword123!";

    private const string adminRole = "Admin";
    private const string userRole = "User";

    // shapes of users.json
    private record SeedUser(string UserName, string Email);
    private record SeedUsers(string Password, List<SeedUser> Users);

    public static void EnsurePopulated(IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var env = scope.ServiceProvider.GetRequiredService<IWebHostEnvironment>();

        // Roles
        if (!roleManager.RoleExistsAsync(adminRole).Result)
            roleManager.CreateAsync(new IdentityRole(adminRole)).Wait();

        if (!roleManager.RoleExistsAsync(userRole).Result)
            roleManager.CreateAsync(new IdentityRole(userRole)).Wait();

        // Admin
        CreateUser(userManager, adminUser, "admin@cineclub.com", adminPassword, adminRole);

        // Regular user
        CreateUser(userManager, regularUser, "user@cineclub.com", regularPassword, userRole);

        // Bulk users from JSON
        var path = Path.Combine(env.ContentRootPath, "Data", "SeedData", "users.json");
        var seed = JsonSerializer.Deserialize<SeedUsers>(File.ReadAllText(path),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;

        foreach (var u in seed.Users)
            CreateUser(userManager, u.UserName, u.Email, seed.Password, userRole);
    }

    private static void CreateUser(UserManager<IdentityUser> userManager, string userName, string email, string password, string role)
    {
        if (userManager.FindByNameAsync(userName).Result != null)
            return;   // already exists

        var user = new IdentityUser { UserName = userName, Email = email, EmailConfirmed = true };
        var result = userManager.CreateAsync(user, password).Result;

        if (result.Succeeded)
            userManager.AddToRoleAsync(user, role).Wait();
    }
}