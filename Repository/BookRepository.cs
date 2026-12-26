using DarElkotb.RepositoryContract;

namespace DarElkotb.Repository;

public class BookRepository(ApplicationDbContext context) : GenericRepository<Book>(context), IBookRepository
{
  private readonly ApplicationDbContext _context = context;
  public async Task<Book?> GetAnyBookAsync() => await _context.Books.FirstOrDefaultAsync();
}
