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
}
