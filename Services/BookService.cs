using DarElkotb.Settings;

namespace DarElkotb.Services;

public class BookService(IWebHostEnvironment webHostEnvironment, UnitOfRepositories repositories)
  : IBookService
{
  private readonly string _imagePath = $"{webHostEnvironment.WebRootPath}/{ImageFolderSettings.ImageFolder}";

  public async Task<IEnumerable<Book>> GetAll() => await repositories.Books.GetAllAsync();

  public async Task Add(AddBookViewModel book)
  {
    // Handle optional cover image
    var coverName = string.Empty;
    if (book.CoverImage.Length > 0)
    {
      coverName = $"{Guid.NewGuid()}{Path.GetExtension(book.CoverImage.FileName)}";
      var path = Path.Combine(_imagePath, coverName);
      await using var stream = File.Create(path);
      await book.CoverImage.CopyToAsync(stream);
    }

    // Add the book to the repository
    await repositories.Books.AddAsync(new Book
    {
      Title = book.Title,
      Description = book.Description ?? "",
      CoverImage = coverName,
      Price = book.Price,
      PublishDate = book.PublishDate ?? DateTime.UtcNow,
      PublisherId = book.PublisherId,
      CategoryId = book.CategoryId,
      AuthorId = book.AuthorId
    });
    await repositories.SaveChangesAsync();
  }

  public async Task Update(EditBookViewModel book)
  {
    // Load existing entity
    var existing = await repositories.Books.GetByIdAsync(book.Id);
    if (existing == null)
      throw new InvalidOperationException($"Book with id {book.Id} not found");

    // Handle optional cover image - if provided, save and replace; otherwise keep existing
    if (book.CoverImage is { Length: > 0 })
    {
      var coverName = $"{Guid.NewGuid()}{Path.GetExtension(book.CoverImage.FileName)}";
      var path = Path.Combine(_imagePath, coverName);
      await using var stream = File.Create(path);
      await book.CoverImage.CopyToAsync(stream);
      existing.CoverImage = coverName;
    }

    // Update fields
    existing.Title = book.Title;
    existing.Description = book.Description ?? existing.Description;
    existing.Price = book.Price;
    existing.PublishDate = book.PublishDate ?? existing.PublishDate;
    existing.PublisherId = book.PublisherId;
    existing.CategoryId = book.CategoryId;
    existing.AuthorId = book.AuthorId;

    repositories.Books.Update(existing);
    await repositories.SaveChangesAsync();
  }

  public async Task<Book?> GetById(int id) => await repositories.Books.GetByIdAsync(id);

  public async Task Delete(int id)
  {
    var book = await repositories.Books.GetByIdAsync(id);

    if (book == null)
      throw new InvalidOperationException($"Book with id {id} not found");

    repositories.Books.Delete(book);
    await repositories.SaveChangesAsync();
  }

  public async Task<Book> GetAnyBook()
  {
    var book = await repositories.Books.GetAnyBookAsync();

    if (book == null)
      throw new InvalidOperationException("No books found");

    return book;
  }
}