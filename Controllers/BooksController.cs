using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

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
  public async Task<ActionResult> Index(string? search, int? categoryId)
  {
    var books = await bookService.Search(search, categoryId);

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

    return View(new BookCatalogueViewModel
    {
      Search = search,
      CategoryId = categoryId,
      Categories = await categoryDropDownService.GetSelectList(),
      Books = bookCards
    });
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
    if (!ModelState.IsValid)
    {
      model.Authors = await authorDropDownService.GetSelectList();
      model.Categories = await categoryDropDownService.GetSelectList();
      model.Publishers = await publisherDropDownService.GetSelectList();
      return View(model);
    }

    await bookService.Add(model);

    return RedirectToAction(nameof(Index));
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
    if (!ModelState.IsValid)
    {
      model.Authors = await authorDropDownService.GetSelectList();
      model.Categories = await categoryDropDownService.GetSelectList();
      model.Publishers = await publisherDropDownService.GetSelectList();
      model.CoverImageUrl = (await bookService.GetById(model.Id))?.CoverImage;
      return View(model);
    }

    await bookService.Update(model);

    return RedirectToAction(nameof(Index));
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
}