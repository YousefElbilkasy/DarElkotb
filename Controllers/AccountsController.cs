using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DarElkotb.Controllers
{
  public class AccountsController(IAccountService accountService) : Controller
  {
    // GET: Accounts/Login
    [HttpGet]
    public IActionResult Login() => View(new LoginDto());

    // POST: Accounts/Login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginDto model)
    {
      if (!ModelState.IsValid)
        return View(model);

      var result = await accountService.Login(model);
      if (result is { Succeeded: true })
        return RedirectToAction(nameof(Index), "Home");

      ModelState.AddModelError("", "البريد الالكتروني او كلمة السر خطأ");
      return View(model);
    }

    // GET: Accounts/Register
    [HttpGet]
    public IActionResult Register() => View(new RegisterDto());

    // POST: Accounts/Register
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterDto model)
    {
      if (!ModelState.IsValid)
        return View(model);

      var result = await accountService.Register(model);

      if (result is { Succeeded: true })
        return RedirectToAction(nameof(Index), "Home");

      if (result != null)
        foreach (var error in result.Errors)
          ModelState.AddModelError("", error.Description);

      return View(model);
    }

    public IActionResult ForgotPassword() => View();

    public IActionResult AccessDenied() => View();

    // GET: Accounts/SignOut
    public new async Task<IActionResult> SignOut()
    {
      await accountService.SignOut();
      return RedirectToAction(nameof(Index), "Home");
    }

  }
}
