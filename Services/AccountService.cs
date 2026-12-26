using Microsoft.AspNetCore.Identity;

namespace DarElkotb.Services;

public class AccountService(SignInManager<IdentityUser<int>> signInManager, UserManager<IdentityUser<int>> userManager)
  : IAccountService
{
  public Task<bool> ForgotPassword(string email)
  {
    throw new NotImplementedException();
  }

  public async Task<SignInResult?> Login(LoginDto loginDto)
  {
    var result = await signInManager.PasswordSignInAsync(loginDto.Email, loginDto.Password, loginDto.RememberMe, false);
    return result;
  }

  public async Task<IdentityResult?> Register(RegisterDto registerDto)
  {
    var user = new IdentityUser<int> { UserName = registerDto.Email, Email = registerDto.Email };
    var result = await userManager.CreateAsync(user, registerDto.Password);
    if (result.Succeeded)
    {
      // Assign the user to the "User" role
      await userManager.AddToRoleAsync(user, nameof(Role.User));

      // Sign in the user
      await signInManager.SignInAsync(user, isPersistent: false);
    }

    return result;
  }

  public async Task SignOut()
  {
    await signInManager.SignOutAsync();
  }
}
