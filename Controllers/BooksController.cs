using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace DarElkotb.Controllers;

public class BooksController(
  IDropDownService<Category> categoryDropDownService,
  IDropDownService<Author> authorDropDownService,
  IDropDownService<Publisher> publisherDropDownService,
  IBookService bookService)
  : Controller
{
  // GET: BooksController
  [HttpGet]
  public async Task<ActionResult> Index()
  {
    var books = await bookService.GetAll();

    var bookCards = books
      .Select(b => new BookCardForIndexViewModel
      {
        Id = b.Id,
        Title = b.Title,
        CoverImage = b.CoverImage,
        Price = b.Price,
        AuthorId = b.AuthorId,
        Author = b.Author,
        CategoryId = b.CategoryId,
        Category = b.Category,
        PublisherId = b.PublisherId,
        Publisher = b.Publisher
      })
      .ToList();

    return View(bookCards);
  }

  [Authorize(Roles = nameof(Role.Admin))]
  [HttpGet]
  public async Task<ActionResult> Add()
  {
    AddBookViewModel model = new()
    {
      Authors = await authorDropDownService.GetSelectList(),

      Categories = await categoryDropDownService.GetSelectList(),

      Publishers = await publisherDropDownService.GetSelectList()
    };
    return View(model);
  }

  [Authorize(Roles = nameof(Role.Admin))]
  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<ActionResult> Add(AddBookViewModel model)
  {
    (model.Authors, model.Publishers, model.Categories) =
      await LoadChoicesAsync(model.AuthorId, model.PublisherId, model.CategoryId);

    if (ModelState.IsValid)
    {
      if (await bookService.Add(model))
        return RedirectToAction(nameof(Index));

      // A choice was deleted while saving: loading the lists again says which one
      (model.Authors, model.Publishers, model.Categories) =
        await LoadChoicesAsync(model.AuthorId, model.PublisherId, model.CategoryId);
    }

    return View(model);
  }

  [HttpGet]
  public async Task<ActionResult> Details(int id)
  {
    var book = await bookService.GetById(id);

    if (book == null)
      return NotFound();

    return View(book);
  }

  [Authorize(Roles = nameof(Role.Admin))]
  [HttpGet]
  public async Task<ActionResult> Edit(int id)
  {
    var book = await bookService.GetById(id);

    if (book == null)
      return NotFound();

    var model = new EditBookViewModel
    {
      Id = book.Id,
      Title = book.Title,
      Description = book.Description,
      Price = book.Price,
      PublishDate = book.PublishDate,
      AuthorId = book.AuthorId,
      CategoryId = book.CategoryId,
      PublisherId = book.PublisherId,
      Authors = await authorDropDownService.GetSelectList(),
      Categories = await categoryDropDownService.GetSelectList(),
      Publishers = await publisherDropDownService.GetSelectList(),
      CoverImageUrl = book.CoverImage
    };

    return View(model);
  }

  [Authorize(Roles = nameof(Role.Admin))]
  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<ActionResult> Edit(EditBookViewModel model)
  {
    // Read before saving: after a refused save, the Book in memory names a cover that was not kept
    model.CoverImageUrl = (await bookService.GetById(model.Id))?.CoverImage;
    (model.Authors, model.Publishers, model.Categories) =
      await LoadChoicesAsync(model.AuthorId, model.PublisherId, model.CategoryId);

    if (ModelState.IsValid)
    {
      if (await bookService.Update(model))
        return RedirectToAction(nameof(Index));

      // A choice was deleted while saving: loading the lists again says which one
      (model.Authors, model.Publishers, model.Categories) =
        await LoadChoicesAsync(model.AuthorId, model.PublisherId, model.CategoryId);
    }

    return View(model);
  }

  // POST: BooksController/Delete/5
  [Authorize(Roles = nameof(Role.Admin))]
  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<ActionResult> Delete(int id)
  {
    await bookService.Delete(id);

    return RedirectToAction(nameof(Index));
  }

  // The lists a Book form offers, with a message beside each choice that is no longer in its list
  private async Task<(
    IEnumerable<SelectListItem> Authors,
    IEnumerable<SelectListItem> Publishers,
    IEnumerable<SelectListItem> Categories)> LoadChoicesAsync(int authorId, int publisherId, int categoryId)
  {
    var authors = await authorDropDownService.GetSelectList();
    var publishers = await publisherDropDownService.GetSelectList();
    var categories = await categoryDropDownService.GetSelectList();

    RequireListed("AuthorId", authorId, authors, "المؤلف المختار لم يعد موجودًا. اختر غيره.");
    RequireListed("PublisherId", publisherId, publishers, "الناشر المختار لم يعد موجودًا. اختر غيره.");
    RequireListed("CategoryId", categoryId, categories, "التصنيف المختار لم يعد موجودًا. اختر غيره.");

    return (authors, publishers, categories);
  }

  private void RequireListed(string field, int id, IEnumerable<SelectListItem> list, string message)
  {
    // A field that already has an error, such as one left unchosen, keeps that one
    if (ModelState.GetFieldValidationState(field) != ModelValidationState.Invalid
      && list.All(item => item.Value != id.ToString()))
      ModelState.AddModelError(field, message);
  }
}