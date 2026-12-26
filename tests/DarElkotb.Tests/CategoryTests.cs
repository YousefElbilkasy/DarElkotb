using DarElkotb.Models;
using DarElkotb.Tests.Infrastructure;

namespace DarElkotb.Tests;

[Collection(StoreCollection.Name)]
public class CategoryTests(StoreApp app) : CatalogueListTests(app)
{
  protected override string List => "/Categories";

  protected override string NameUsedBy(string bookTitle) => $"تصنيف {bookTitle}";

  protected override Task DeleteFromDatabaseAsync(int id) => App.Store.DeleteDirectlyAsync<Category>(id);
}
