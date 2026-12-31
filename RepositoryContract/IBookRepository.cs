namespace DarElkotb.RepositoryContract;

public interface IBookRepository
{
  /// <summary>Books of the Category whose title or Author contains the text; a null or blank value narrows nothing.</summary>
  Task<IEnumerable<Book>> SearchAsync(string? search, int? categoryId);
  Task<Book?> GetByIdAsync(int id);
  Task AddAsync(Book entity);
  void Update(Book entity);
  void Delete(Book entity);
  Task<Book?> GetAnyBookAsync();
}
