using DarElkotb.Models;
using DarElkotb.Tests.Infrastructure;

namespace DarElkotb.Tests;

[Collection(StoreCollection.Name)]
public class PublisherTests(StoreApp app) : CatalogueListTests(app)
{
  protected override string List => "/Publishers";

  protected override string NameUsedBy(string bookTitle) => $"ناشر {bookTitle}";

  protected override Task DeleteFromDatabaseAsync(int id) => App.Store.DeleteDirectlyAsync<Publisher>(id);

  [Fact]
  public async Task The_description_email_and_address_are_saved_and_may_be_cleared()
  {
    var admin = await App.SignInAdminAsync();
    var name = NewName();
    await admin.SubmitAsync("/Publishers/Add", new()
    {
      ["Name"] = name,
      ["Description"] = "تنشر كتب العلوم",
      ["ContactEmail"] = "science@example.com",
      ["Address"] = "الإسكندرية"
    });
    var edit = $"/Publishers/Edit/{await admin.IdOfAsync(List, name)}";

    var saved = await admin.OpenAsync(edit);
    Assert.Equal("تنشر كتب العلوم", saved.ValueOf("Description"));
    Assert.Equal("science@example.com", saved.ValueOf("ContactEmail"));
    Assert.Equal("الإسكندرية", saved.ValueOf("Address"));

    var page = await admin.SubmitAsync(edit, new()
    {
      ["Name"] = name,
      ["Description"] = "",
      ["ContactEmail"] = "   ",
      ["Address"] = ""
    });

    Assert.Equal(List, page.Path);
    var cleared = await admin.OpenAsync(edit);
    Assert.Equal("", cleared.ValueOf("Description"));
    Assert.Equal("", cleared.ValueOf("ContactEmail"));
    Assert.Equal("", cleared.ValueOf("Address"));
  }

  [Theory]
  [InlineData("Description", 2501, "الحد المسموح به 2500 حرف")]
  [InlineData("Address", 501, "الحد المسموح به 500 حرف")]
  [InlineData("ContactEmail", 701, "الحد المسموح به 700 حرف")]
  [InlineData("ContactEmail", 0, "اكتب بريدًا إلكترونيًا صحيحًا")]
  public async Task A_wrong_value_is_refused_beside_its_field(string field, int length, string message)
  {
    var admin = await App.SignInAdminAsync();
    var name = NewName();
    var typed = field == "ContactEmail"
      ? length == 0 ? "ليس بريدًا" : "a@".PadRight(length, 'b')
      : new string('ب', length);

    var page = await admin.SubmitAsync("/Publishers/Add", new() { ["Name"] = name, [field] = typed });

    Assert.Equal("/Publishers/Add", page.Path);
    Assert.Equal(message, page.ErrorFor(field));
    Assert.Equal(typed, page.ValueOf(field));
    Assert.Equal(name, page.ValueOf("Name"));
    Assert.Null((await admin.OpenAsync(List)).Entry(name));
  }
}
