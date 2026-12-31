using System.Net;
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
    var admin = await app.SignInAdminAsync();
    var name = $"اسم {Guid.NewGuid():N}";
    await admin.SubmitAsync($"{list}/Add", new() { ["Name"] = name });
    var id = await admin.IdOfAsync(list, name);
    var book = 0;
    app.BeforeNextDelete(async () => book = await app.Store.AddBookUnderAsync(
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
}
