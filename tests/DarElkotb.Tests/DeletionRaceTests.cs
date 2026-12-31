using System.Net;
using DarElkotb.Models;
using DarElkotb.Tests.Infrastructure;

namespace DarElkotb.Tests;

[Collection(StoreCollection.Name)]
public class DeletionRaceTests(RacingStoreApp app) : IClassFixture<RacingStoreApp>
{
  [Theory]
  [InlineData("/Categories")]
  [InlineData("/Publishers")]
  [InlineData("/Authors")]
  public async Task A_Book_added_while_one_is_being_deleted_gets_the_same_refusal(string list)
  {
    var (admin, name, id) = await AddOneAsync(list);
    var book = 0;
    app.BeforeNext("DELETE FROM", async () => book = await app.Store.AddBookUnderAsync(
      $"كتاب {Guid.NewGuid():N}",
      categoryId: list == "/Categories" ? id : null,
      publisherId: list == "/Publishers" ? id : null,
      authorId: list == "/Authors" ? id : null));

    var page = await admin.SubmitAsync($"{list}/Delete/{id}", []);

    Assert.NotEqual(0, book);
    Assert.Equal(HttpStatusCode.OK, page.Status);
    Assert.Contains("لا يمكن حذف", page.Text);
    Assert.NotNull((await admin.OpenAsync(list)).Entry(name));
    Assert.Equal(HttpStatusCode.OK, (await admin.OpenAsync($"/Books/Details/{book}")).Status);
  }

  [Theory]
  [InlineData("/Categories")]
  [InlineData("/Publishers")]
  [InlineData("/Authors")]
  public async Task Deleting_one_that_was_deleted_a_moment_before_answers_404(string list)
  {
    var (admin, _, id) = await AddOneAsync(list);
    app.BeforeNext("DELETE FROM", () => DeleteElsewhereAsync(list, id));

    var page = await admin.SubmitAsync($"{list}/Delete/{id}", []);

    Assert.Equal(HttpStatusCode.NotFound, page.Status);
  }

  [Theory]
  [InlineData("/Categories")]
  [InlineData("/Publishers")]
  [InlineData("/Authors")]
  public async Task Saving_an_edit_to_one_deleted_a_moment_before_answers_404(string list)
  {
    var (admin, _, id) = await AddOneAsync(list);
    // The table has the same name as the address of its list
    app.BeforeNext($"UPDATE [{list.TrimStart('/')}]", () => DeleteElsewhereAsync(list, id));

    var page = await admin.SubmitAsync($"{list}/Edit/{id}", new() { ["Name"] = $"اسم {Guid.NewGuid():N}" });

    Assert.Equal(HttpStatusCode.NotFound, page.Status);
  }

  private async Task<(HttpClient Admin, string Name, int Id)> AddOneAsync(string list)
  {
    var admin = await app.SignInAdminAsync();
    var name = $"اسم {Guid.NewGuid():N}";
    await admin.SubmitAsync($"{list}/Add", new() { ["Name"] = name });

    return (admin, name, await admin.IdOfAsync(list, name));
  }

  private Task DeleteElsewhereAsync(string list, int id) => list switch
  {
    "/Categories" => app.Store.DeleteDirectlyAsync<Category>(id),
    "/Publishers" => app.Store.DeleteDirectlyAsync<Publisher>(id),
    "/Authors" => app.Store.DeleteDirectlyAsync<Author>(id),
    _ => throw new ArgumentOutOfRangeException(nameof(list))
  };
}
