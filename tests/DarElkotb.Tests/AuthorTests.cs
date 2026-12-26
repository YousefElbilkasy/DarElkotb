using DarElkotb.Models;
using DarElkotb.Tests.Infrastructure;

namespace DarElkotb.Tests;

[Collection(StoreCollection.Name)]
public class AuthorTests(StoreApp app) : CatalogueListTests(app)
{
  private const string DefaultPortrait = "/assets/images/authors/default.jpg";

  protected override string List => "/Authors";

  protected override string NameUsedBy(string bookTitle) => $"مؤلف {bookTitle}";

  protected override Task DeleteFromDatabaseAsync(int id) => App.Store.DeleteDirectlyAsync<Author>(id);

  [Fact]
  public async Task A_new_Author_gets_the_default_portrait_whatever_is_posted()
  {
    var admin = await App.SignInAdminAsync();
    var name = NewName();

    var page = await admin.SubmitAsync("/Authors/Add", new()
    {
      ["Name"] = name,
      ["ProfileImage"] = "malik.jpg"
    });

    Assert.Equal(DefaultPortrait, PortraitOf(page, name));
  }

  [Fact]
  public async Task Editing_an_Author_saves_the_biography_and_keeps_the_portrait()
  {
    var admin = await App.SignInAdminAsync();
    var (name, newName) = (NewName(), NewName());
    await App.Store.AddAuthorAsync(name, portrait: "malik.jpg");
    var edit = $"/Authors/Edit/{await admin.IdOfAsync(List, name)}";

    var page = await admin.SubmitAsync(edit, new()
    {
      ["Name"] = newName,
      ["Bio"] = "عالمة في الفلك",
      ["ProfileImage"] = "default.jpg"
    });

    Assert.Equal("/assets/images/authors/malik.jpg", PortraitOf(page, newName));
    Assert.Equal("عالمة في الفلك", (await admin.OpenAsync(edit)).ValueOf("Bio"));
  }

  [Fact]
  public async Task An_overlong_biography_is_refused_beside_its_field()
  {
    var admin = await App.SignInAdminAsync();
    var name = NewName();
    var typed = new string('ب', 2501);

    var page = await admin.SubmitAsync("/Authors/Add", new() { ["Name"] = name, ["Bio"] = typed });

    Assert.Equal("/Authors/Add", page.Path);
    Assert.Equal("الحد المسموح به 2500 حرف", page.ErrorFor("Bio"));
    Assert.Equal(typed, page.ValueOf("Bio"));
    Assert.Null((await admin.OpenAsync(List)).Entry(name));
  }

  private static string PortraitOf(Page list, string name) =>
    list.Entry(name)!.QuerySelector("img")!.GetAttribute("src")!.Split('?')[0];
}
