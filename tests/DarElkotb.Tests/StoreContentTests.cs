using System.Net;
using DarElkotb.Tests.Infrastructure;

namespace DarElkotb.Tests;

[Collection(StoreCollection.Name)]
public class StoreContentTests(StoreApp app)
{
  private static readonly string[] ManagementLists =
  [
    "/Categories", "/Categories/Add", "/Publishers", "/Publishers/Add", "/Authors", "/Authors/Add"
  ];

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
    foreach (var (_, page) in await EveryPageAsync())
      AssertNoneOf(page, "مكتبة", "مكتبت", "رقمي");
  }

  [Fact]
  public async Task The_home_page_shows_no_invented_figures_or_offers()
  {
    await app.Store.ClearBooksAsync();
    await app.Store.AddBookAsync("كتاب في علم الفلك");

    var page = await app.CreateVisitor().OpenAsync("/");

    // Books, readers, rating and savings, then the claims about payment and offers
    string[] claims = ["+1000", "1200+", "5000+", "آلاف", "4.8", "40%", "100%", "خيارات دفع", "عروض حصرية"];
    foreach (var claim in claims)
      Assert.DoesNotContain(claim, page.Text);
  }

  [Fact]
  public async Task Features_that_do_not_exist_are_not_offered()
  {
    foreach (var (_, page) in await EveryPageAsync())
    {
      AssertNoneOf(page, "المفضلة", "مشاركة", "الملف الشخصي", "نسيت كلمة المرور", "أضف للسلة");
      Assert.False(page.Has("[class*='bi-star']"), $"{page.Path} still shows a rating");
    }
  }

  [Fact]
  public async Task Every_link_goes_somewhere()
  {
    // Each link once for each person who is shown it, with the page it was first seen on
    var links = new Dictionary<(HttpClient Person, string Url), string>();
    foreach (var (person, page) in await EveryPageAsync())
    {
      // "#" alone is only right for a link that opens a menu
      Assert.False(page.Has("a[href='#']:not([data-bs-toggle])"), $"{page.Path} has a link to nowhere");

      foreach (var url in page.Links.Where(IsSafeToOpen))
        links.TryAdd((person, url), page.Path);
    }

    foreach (var ((person, url), from) in links)
    {
      var target = await person.OpenAsync(url);

      Assert.True(target.Status == HttpStatusCode.OK, $"{from} links to {url}, which answers {(int)target.Status}");
    }
  }

  // Signing out would turn the person into a Visitor, and a test must never delete through a link
  private static bool IsSafeToOpen(string url) =>
    !url.StartsWith("/Accounts/SignOut", StringComparison.OrdinalIgnoreCase)
    && !url.Contains("/Delete", StringComparison.OrdinalIgnoreCase);

  [Fact]
  public async Task There_is_no_forgotten_password_page()
  {
    var page = await app.CreateVisitor().OpenAsync("/Accounts/ForgotPassword");

    Assert.Equal(HttpStatusCode.NotFound, page.Status);
  }

  /// <summary>Every page of the site, as each of the people who can open it sees it.</summary>
  private async Task<List<(HttpClient Person, Page Page)>> EveryPageAsync()
  {
    await app.Store.ClearBooksAsync();
    var book = await app.Store.AddBookAsync("كتاب في علم الفلك");

    string[] shoppingPages = ["/", "/Books", $"/Books/Details/{book}", "/Accounts/AccessDenied"];
    var visits = new (HttpClient Person, string[] Urls)[]
    {
      (app.CreateVisitor(), [.. shoppingPages, "/Accounts/Login", "/Accounts/Register"]),
      (await app.SignInCustomerAsync(), shoppingPages),
      (await app.SignInAdminAsync(), [.. shoppingPages, "/Books/Add", $"/Books/Edit/{book}", .. ManagementLists])
    };

    var pages = new List<(HttpClient, Page)>();
    foreach (var (person, urls) in visits)
    {
      foreach (var url in urls)
      {
        var page = await person.OpenAsync(url);
        Assert.Equal(HttpStatusCode.OK, page.Status);
        Assert.Equal(url, page.Path);
        pages.Add((person, page));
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
