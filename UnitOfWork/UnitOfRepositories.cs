using System.Linq.Expressions;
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

  /// <summary>Deletes a Category, Publisher or Author, unless it still has Books.</summary>
  /// <param name="hasBooks">True when the one with this id still has Books.</param>
  public async Task<DeletionResult> DeleteUnlessItHasBooksAsync<TEntity>(
    GenericRepository<TEntity> repository, int id, Expression<Func<TEntity, bool>> hasBooks)
    where TEntity : class
  {
    var entity = await repository.GetByIdAsync(id);
    if (entity is null)
      return DeletionResult.NotFound;

    if (await repository.AnyAsync(hasBooks))
      return DeletionResult.HasBooks;

    repository.Delete(entity);
    return await TrySaveDeletionAsync() ? DeletionResult.Deleted : DeletionResult.HasBooks;
  }

  private async Task<bool> TrySaveDeletionAsync()
  {
    await context.SaveChangesAsync();
    return true;
  }
}