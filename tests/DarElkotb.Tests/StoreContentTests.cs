using System.Net;
using DarElkotb.Tests.Infrastructure;

namespace DarElkotb.Tests;

[Collection(StoreCollection.Name)]
public class StoreContentTests(StoreApp app)
{
  [Fact]
  public async Task The_home_page_says_the_store_sells_printed_Books_with_Cash_on_Delivery()
  {
    var page = await app.CreateVisitor().OpenAsync("/");

    Assert.Contains("الكتب المطبوعة", page.Text);
    Assert.Contains("نقدًا عند الاستلام", page.Text);
  }

  [Fact]
  public async Task No_page_calls_the_store_a_library()
  {
    foreach (var page in await EveryPageAsync())
      AssertNoneOf(page, "مكتبة", "مكتبت", "رقمي");
  }

  /// <summary>Every page of the site, as each of the people who can open it sees it.</summary>
  private async Task<List<Page>> EveryPageAsync()
  {
    await app.Store.ClearBooksAsync();
    var book = await app.Store.AddBookAsync("كتاب في علم الفلك");

    string[] shoppingPages = ["/", "/Books", $"/Books/Details/{book}", "/Accounts/AccessDenied"];
    var visits = new (HttpClient Person, string[] Urls)[]
    {
      (app.CreateVisitor(), [.. shoppingPages, "/Accounts/Login", "/Accounts/Register"]),
      (await app.SignInCustomerAsync(), shoppingPages),
      (await app.SignInAdminAsync(), [.. shoppingPages, "/Books/Add", $"/Books/Edit/{book}"])
    };

    var pages = new List<Page>();
    foreach (var (person, urls) in visits)
    {
      foreach (var url in urls)
      {
        var page = await person.OpenAsync(url);
        Assert.Equal(HttpStatusCode.OK, page.Status);
        Assert.Equal(url, page.Path);
        pages.Add(page);
      }
    }

    return pages;
  }

  private static void AssertNoneOf(Page page, params string[] phrases)
  {
    foreach (var phrase in phrases)
      Assert.False(page.Source.Contains(phrase), $"{page.Path} still says \"{phrase}\"");
  }
}
