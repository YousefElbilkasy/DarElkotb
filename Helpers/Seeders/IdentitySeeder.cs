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

  public static async Task SeedAdminUserAsync(
    UserManager<IdentityUser<int>> userManager, IConfiguration configuration, ILogger logger)
  {
    // Set AdminUser:Email and AdminUser:Password outside source control; without them no admin is created
    var adminEmail = configuration["AdminUser:Email"];
    var adminPassword = configuration["AdminUser:Password"];
    if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
      return;

    var admin = await userManager.FindByEmailAsync(adminEmail);
    if (admin == null)
    {
      admin = new IdentityUser<int> { UserName = adminEmail, Email = adminEmail };
      ThrowIfFailed(await userManager.CreateAsync(admin, adminPassword), "create the admin user");
    }
    else if (await userManager.IsInRoleAsync(admin, nameof(Role.Admin)))
    {
      return;
    }
    else if (!await MayBecomeAdminAsync(userManager, admin, adminPassword))
    {
      logger.LogWarning("The account in AdminUser:Email already exists with a password other than AdminUser:Password, so it was not made an admin.");
      return;
    }

    ThrowIfFailed(await userManager.AddToRoleAsync(admin, nameof(Role.Admin)), "give the admin user its role");
  }

  // Anyone can register with any email, so the email alone does not prove who owns the account.
  // Only the site owner knows the configured password, so an account that uses it is theirs.
  private static Task<bool> MayBecomeAdminAsync(
    UserManager<IdentityUser<int>> userManager, IdentityUser<int> account, string adminPassword) =>
    userManager.CheckPasswordAsync(account, adminPassword);

  private static void ThrowIfFailed(IdentityResult result, string action)
  {
    if (!result.Succeeded)
      throw new InvalidOperationException(
        $"Could not {action}: {string.Join(" ", result.Errors.Select(e => e.Description))}");
  }
}
