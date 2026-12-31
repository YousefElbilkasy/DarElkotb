using DarElkotb.Data;
using DarElkotb.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DarElkotb.Tests.Infrastructure;

/// <summary>
/// Puts the store in the state a test starts from. It writes to the database directly;
/// what a test checks afterwards, it reads from the pages.
/// </summary>
public class StoreState(IServiceProvider services)
{
  public Task ClearBooksAsync() =>
    WithDatabaseAsync(context => context.Books.ExecuteDeleteAsync());

  /// <summary>Adds a Book with an Author, Publisher and Category of its own.</summary>
  public async Task<int> AddBookAsync(string title, decimal price = 100)
  {
    var book = new Book
    {
      Title = title,
      Description = $"وصف {title}",
      Price = price,
      CoverImage = "default.svg",
      PublishDate = new DateTime(2020, 1, 1),
      Author = new Author { Name = $"مؤلف {title}" },
      Publisher = new Publisher { Name = $"ناشر {title}" },
      Category = new Category { Name = $"تصنيف {title}" }
    };

    await WithDatabaseAsync(async context =>
    {
      context.Books.Add(book);
      return await context.SaveChangesAsync();
    });

    return book.Id;
  }

  private async Task WithDatabaseAsync(Func<ApplicationDbContext, Task<int>> change)
  {
    await using var scope = services.CreateAsyncScope();
    await change(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>());
  }

  /// <summary>Deletes a row without asking the application, so only the database's own rules apply.</summary>
  public Task DeleteDirectlyAsync<TEntity>(int id) where TEntity : class =>
    WithDatabaseAsync(context => context.Set<TEntity>()
      .Where(entity => EF.Property<int>(entity, "Id") == id)
      .ExecuteDeleteAsync());

  public Task AddAuthorAsync(string name, string portrait) =>
    WithDatabaseAsync(context =>
    {
      context.Authors.Add(new Author { Name = name, ProfileImage = portrait });
      return context.SaveChangesAsync();
    });

  /// <summary>
  /// Adds a Book to a Category, Publisher or Author that already exists. It gets new ones for those not given.
  /// </summary>
  public async Task<int> AddBookUnderAsync(
    string title, int? categoryId = null, int? publisherId = null, int? authorId = null)
  {
    var book = new Book
    {
      Title = title,
      Price = 100,
      CoverImage = "default.svg",
      PublishDate = new DateTime(2020, 1, 1)
    };

    if (categoryId is { } category) book.CategoryId = category;
    else book.Category = new Category { Name = $"تصنيف {title}" };

    if (publisherId is { } publisher) book.PublisherId = publisher;
    else book.Publisher = new Publisher { Name = $"ناشر {title}" };

    if (authorId is { } author) book.AuthorId = author;
    else book.Author = new Author { Name = $"مؤلف {title}" };

    await WithDatabaseAsync(context =>
    {
      context.Books.Add(book);
      return context.SaveChangesAsync();
    });

    return book.Id;
  }
}
