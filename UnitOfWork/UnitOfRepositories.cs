using DarElkotb.RepositoryContract;

namespace DarElkotb.UnitOfWork;

public class UnitOfRepositories(ApplicationDbContext context)
{
  private IBookRepository? _books;
  public IBookRepository Books => _books ??= new BookRepository(context);
  private GenericRepository<Author>? _authors;
  public GenericRepository<Author> Authors => _authors ??= new GenericRepository<Author>(context);
  private GenericRepository<Category>? _categories;
  public GenericRepository<Category> Categories => _categories ??= new GenericRepository<Category>(context);
  private GenericRepository<Publisher>? _publishers;
  public GenericRepository<Publisher> Publishers => _publishers ??= new GenericRepository<Publisher>(context);

  public void SaveChanges()
  {
    context.SaveChanges();
  }
  public async Task SaveChangesAsync()
  {
    await context.SaveChangesAsync();
  }
}