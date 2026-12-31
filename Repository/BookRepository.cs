using DarElkotb.RepositoryContract;

namespace DarElkotb.Repository;

public class BookRepository(ApplicationDbContext context) : GenericRepository<Book>(context), IBookRepository
{
  private readonly ApplicationDbContext _context = context;

  public async Task<IEnumerable<Book>> SearchAsync(string? search, int? categoryId)
  {
    // Nothing runs until ToListAsync, so each condition added here becomes part of the one SQL query
    IQueryable<Book> books = _context.Books
      .Include(b => b.Author)
      .Include(b => b.Publisher)
      .Include(b => b.Category);

    if (categoryId is not null)
      books = books.Where(b => b.CategoryId == categoryId);

    if (!string.IsNullOrWhiteSpace(search))
    {
      // Contains escapes LIKE's wildcards, so %, _ and [ are searched for as they are typed
      var text = search.Trim();
      books = books.Where(b => b.Title.Contains(text) || b.Author.Name.Contains(text));
    }

    return await books.OrderBy(b => b.Id).ToListAsync();
  }

  public async Task<Book?> GetAnyBookAsync() => await _context.Books.FirstOrDefaultAsync();
}
