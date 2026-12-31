using System.Linq.Expressions;
using DarElkotb.RepositoryContract;
using Microsoft.Data.SqlClient;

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

  // True when the deletion was saved. A Book can arrive after the check above; the database then
  // refuses, and that must come back as false. Any other failure must still reach the error page.
  private async Task<bool> TrySaveDeletionAsync()
  {
    try
    {
      await context.SaveChangesAsync();
      return true;
    }
    // 547 is SQL Server's "a constraint refused this": here, a Book still points at the row
    catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 547 })
    {
      return false;
    }
  }
}