using Microsoft.AspNetCore.Identity;

namespace DarElkotb.Helpers.Seeders;

public static class IdentitySeeder
{
  public static async Task SeedRolesAsync(RoleManager<IdentityRole<int>> roleManager)
  {
    foreach (var roleName in Enum.GetNames<Role>())
    {
      if (!await roleManager.RoleExistsAsync(roleName))
        await roleManager.CreateAsync(new IdentityRole<int>(roleName));
    }
  }

  public static async Task SeedAdminUserAsync(UserManager<IdentityUser<int>> userManager, IConfiguration configuration)
  {
    // Set AdminUser:Email and AdminUser:Password outside source control; without them no admin is created
    var adminEmail = configuration["AdminUser:Email"];
    var adminPassword = configuration["AdminUser:Password"];
    if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
      return;

    if (await userManager.FindByEmailAsync(adminEmail) == null)
    {
      var admin = new IdentityUser<int> { UserName = adminEmail, Email = adminEmail };
      var result = await userManager.CreateAsync(admin, adminPassword);
      if (!result.Succeeded)
        throw new InvalidOperationException(
          $"Could not create the admin user: {string.Join(" ", result.Errors.Select(e => e.Description))}");

      await userManager.AddToRoleAsync(admin, nameof(Role.Admin));
    }
  }
}
