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
    try
    {
      // False when a Book arrived after the check above
      return await SaveUnlessRefusedAsync() ? DeletionResult.Deleted : DeletionResult.HasBooks;
    }
    catch (DbUpdateConcurrencyException)
    {
      // Someone else deleted it after it was found above: a double click, or another Admin
      return DeletionResult.NotFound;
    }
  }

  /// <summary>
  /// Saves, unless a foreign key forbids it: a row still points at what is being deleted, or
  /// what is being pointed at has been deleted. False then, and nothing is saved.
  /// </summary>
  public async Task<bool> SaveUnlessRefusedAsync()
  {
    try
    {
      await context.SaveChangesAsync();
      return true;
    }
    // 547 is SQL Server's "a constraint refused this". Any other failure is not caught
    catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 547 })
    {
      return false;
    }
  }

  /// <summary>Saves changes to a row, unless it has been deleted meanwhile: false then.</summary>
  public async Task<bool> SaveUnlessGoneAsync()
  {
    try
    {
      await context.SaveChangesAsync();
      return true;
    }
    catch (DbUpdateConcurrencyException)
    {
      return false;
    }
  }
}