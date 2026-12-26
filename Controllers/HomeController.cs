using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace DarElkotb.Controllers;

public class HomeController(IBookService bookService) : Controller
{
  public async Task<IActionResult> Index()
  {
    var book = await bookService.GetAnyBook();
    return View(book);
  }

  [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
  public IActionResult Error() =>
    View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
