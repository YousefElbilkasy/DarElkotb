using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DarElkotb.Controllers;

[Authorize(Roles = nameof(Role.Admin))]
public class CategoriesController(ICategoryService categoryService) : Controller
{
  private const string Refusal =
    "لا يمكن حذف هذا التصنيف لأنه ما زالت فيه كتب. انقل كتبه إلى تصنيف آخر أو احذفها أولًا.";

  [HttpGet]
  public async Task<IActionResult> Index() => View(await categoryService.GetAll());

  [HttpGet]
  public IActionResult Add() => View(new CategoryViewModel());

  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Add(CategoryViewModel model)
  {
    if (!ModelState.IsValid)
      return View(model);

    await categoryService.Add(model);
    return RedirectToAction(nameof(Index));
  }

  [HttpGet]
  public async Task<IActionResult> Edit([FromRoute] int id)
  {
    var category = await categoryService.GetById(id);

    return category is null ? NotFound() : View(new CategoryViewModel { Name = category.Name });
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Edit([FromRoute] int id, CategoryViewModel model)
  {
    if (!ModelState.IsValid)
      return await categoryService.GetById(id) is null ? NotFound() : View(model);

    return await categoryService.Update(id, model) ? RedirectToAction(nameof(Index)) : NotFound();
  }

  [HttpGet]
  public async Task<IActionResult> Delete([FromRoute] int id)
  {
    var category = await categoryService.GetById(id);

    return category is null ? NotFound() : Confirmation(category);
  }

  [HttpPost, ActionName(nameof(Delete))]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> DeleteConfirmed([FromRoute] int id)
  {
    var category = await categoryService.GetById(id);
    if (category is null)
      return NotFound();

    return await categoryService.Delete(id) switch
    {
      DeletionResult.Deleted => RedirectToAction(nameof(Index)),
      DeletionResult.HasBooks => Confirmation(category, Refusal),
      _ => NotFound()
    };
  }

  private ViewResult Confirmation(Category category, string? refusal = null) =>
    View("ConfirmDeletion", new ConfirmDeletionViewModel(category.Id, category.Name, "حذف تصنيف", refusal));
}
