using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DarElkotb.Controllers;

[Authorize(Roles = nameof(Role.Admin))]
public class PublishersController(IPublisherService publisherService) : Controller
{
  private const string Refusal =
    "لا يمكن حذف هذا الناشر لأن له كتبًا في المتجر. غيّر ناشر كتبه أو احذفها أولًا.";

  [HttpGet]
  public async Task<IActionResult> Index() => View(await publisherService.GetAll());

  [HttpGet]
  public IActionResult Add() => View(new PublisherViewModel());

  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Add(PublisherViewModel model)
  {
    if (!ModelState.IsValid)
      return View(model);

    await publisherService.Add(model);
    return RedirectToAction(nameof(Index));
  }

  [HttpGet]
  public async Task<IActionResult> Edit([FromRoute] int id)
  {
    var publisher = await publisherService.GetById(id);

    return publisher is null ? NotFound() : View(new PublisherViewModel
    {
      Name = publisher.Name,
      Description = publisher.Description,
      ContactEmail = publisher.ContactEmail,
      Address = publisher.Address
    });
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Edit([FromRoute] int id, PublisherViewModel model)
  {
    if (!ModelState.IsValid)
      return await publisherService.GetById(id) is null ? NotFound() : View(model);

    return await publisherService.Update(id, model) ? RedirectToAction(nameof(Index)) : NotFound();
  }

  [HttpGet]
  public async Task<IActionResult> Delete([FromRoute] int id)
  {
    var publisher = await publisherService.GetById(id);

    return publisher is null ? NotFound() : Confirmation(publisher);
  }

  [HttpPost, ActionName(nameof(Delete))]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> DeleteConfirmed([FromRoute] int id)
  {
    var publisher = await publisherService.GetById(id);
    if (publisher is null)
      return NotFound();

    return await publisherService.Delete(id) switch
    {
      DeletionResult.Deleted => RedirectToAction(nameof(Index)),
      DeletionResult.HasBooks => Confirmation(publisher, Refusal),
      _ => NotFound()
    };
  }

  private ViewResult Confirmation(Publisher publisher, string? refusal = null) =>
    View("ConfirmDeletion", new ConfirmDeletionViewModel(publisher.Id, publisher.Name, "حذف ناشر", refusal));
}
