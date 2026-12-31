using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DarElkotb.Controllers;

[Authorize(Roles = nameof(Role.Admin))]
public class AuthorsController(IAuthorService authorService) : Controller
{
  private const string Refusal =
    "لا يمكن حذف هذا المؤلف لأن له كتبًا في المتجر. غيّر مؤلف كتبه أو احذفها أولًا.";

  [HttpGet]
  public async Task<IActionResult> Index() => View(await authorService.GetAll());

  [HttpGet]
  public IActionResult Add() => View(new AuthorViewModel());

  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Add(AuthorViewModel model)
  {
    if (!ModelState.IsValid)
      return View(model);

    await authorService.Add(model);
    return RedirectToAction(nameof(Index));
  }

  [HttpGet]
  public async Task<IActionResult> Edit([FromRoute] int id)
  {
    var author = await authorService.GetById(id);

    return author is null ? NotFound() : View(new AuthorViewModel { Name = author.Name, Bio = author.Bio });
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Edit([FromRoute] int id, AuthorViewModel model)
  {
    if (!ModelState.IsValid)
      return await authorService.GetById(id) is null ? NotFound() : View(model);

    return await authorService.Update(id, model) ? RedirectToAction(nameof(Index)) : NotFound();
  }

  [HttpGet]
  public async Task<IActionResult> Delete([FromRoute] int id)
  {
    var author = await authorService.GetById(id);

    return author is null ? NotFound() : Confirmation(author);
  }

  [HttpPost, ActionName(nameof(Delete))]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> DeleteConfirmed([FromRoute] int id)
  {
    var author = await authorService.GetById(id);
    if (author is null)
      return NotFound();

    return await authorService.Delete(id) switch
    {
      DeletionResult.Deleted => RedirectToAction(nameof(Index)),
      DeletionResult.HasBooks => Confirmation(author, Refusal),
      _ => NotFound()
    };
  }

  private ViewResult Confirmation(Author author, string? refusal = null) =>
    View("ConfirmDeletion", new ConfirmDeletionViewModel(author.Id, author.Name, "حذف مؤلف", refusal));
}
