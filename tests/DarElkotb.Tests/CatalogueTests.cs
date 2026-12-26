using DarElkotb.Tests.Infrastructure;

namespace DarElkotb.Tests;

/// <summary>Browsing, filtering and searching the catalogue, all as a Visitor.</summary>
[Collection(StoreCollection.Name)]
public class CatalogueTests(StoreApp app)
{
  private const string NoMatches = "لا توجد كتب مطابقة";
  private const string EmptyStore = "لا توجد كتب في المتجر";
  private const string ShowAllBooks = "عرض كل الكتب";

  [Fact]
  public async Task The_filter_lists_the_stored_Categories()
  {
    await app.Store.ClearBooksAsync();
    await app.Store.AddBookAsync("النجوم", category: "فلك");

    var page = await OpenCatalogueAsync();

    Assert.NotNull(CategoryValue(page, "فلك"));
    Assert.Null(CategoryValue(page, "الأدب"));
  }

  [Fact]
  public async Task Choosing_a_Category_shows_only_its_Books()
  {
    await app.Store.ClearBooksAsync();
    await app.Store.AddBookAsync("النجوم", category: "فلك");
    await app.Store.AddBookAsync("الكواكب", category: "فلك");
    await app.Store.AddBookAsync("الأنهار", category: "جغرافيا");
    var astronomy = CategoryValue(await OpenCatalogueAsync(), "فلك")!;

    var page = await OpenCatalogueAsync(categoryId: astronomy);

    Assert.Equal(["النجوم", "الكواكب"], Titles(page));
    Assert.Equal(astronomy, page.Document.QuerySelector("select[name=categoryId] option[selected]")?.GetAttribute("value"));
  }

  [Fact]
  public async Task A_filtered_catalogue_leads_back_to_all_Books()
  {
    await app.Store.ClearBooksAsync();
    await app.Store.AddBookAsync("النجوم", category: "فلك");
    await app.Store.AddBookAsync("الأنهار", category: "جغرافيا");
    var everything = await OpenCatalogueAsync();
    var filtered = await OpenCatalogueAsync(categoryId: CategoryValue(everything, "فلك"));

    var back = LinkSaying(filtered, ShowAllBooks);

    Assert.Null(LinkSaying(everything, ShowAllBooks));
    Assert.Equal(["النجوم", "الأنهار"], Titles(await app.CreateVisitor().OpenAsync(back!)));
  }

  [Fact]
  public async Task A_Category_with_no_Books_says_nothing_matches()
  {
    await app.Store.AddBookAsync("النجوم", category: "فلك");
    await app.Store.ClearBooksAsync();
    await app.Store.AddBookAsync("الأنهار", category: "جغرافيا");
    var astronomy = CategoryValue(await OpenCatalogueAsync(), "فلك");

    var page = await OpenCatalogueAsync(categoryId: astronomy);

    Assert.Empty(Titles(page));
    Assert.Contains(NoMatches, page.Text);
    Assert.DoesNotContain(EmptyStore, page.Text);
  }

  [Fact]
  public async Task A_Category_that_does_not_exist_says_nothing_matches()
  {
    await app.Store.ClearBooksAsync();
    await app.Store.AddBookAsync("النجوم");

    var page = await OpenCatalogueAsync(categoryId: "999999");

    Assert.Empty(Titles(page));
    Assert.Contains(NoMatches, page.Text);
  }

  [Fact]
  public async Task A_store_with_no_Books_says_so()
  {
    await app.Store.ClearBooksAsync();

    var page = await OpenCatalogueAsync();

    Assert.Contains(EmptyStore, page.Text);
    Assert.DoesNotContain(NoMatches, page.Text);
  }

  /// <summary>The catalogue at the address the search form would lead to.</summary>
  private Task<Page> OpenCatalogueAsync(string? search = null, string? categoryId = null) =>
    app.CreateVisitor().OpenAsync(
      $"/Books?search={Uri.EscapeDataString(search ?? "")}&categoryId={categoryId}");

  private static string[] Titles(Page page) =>
    page.Document.QuerySelectorAll(".book-card .card-title").Select(title => title.TextContent.Trim()).ToArray();

  private static string? CategoryValue(Page page, string name) =>
    page.Document.QuerySelectorAll("select[name=categoryId] option")
      .FirstOrDefault(option => option.TextContent.Trim() == name)
      ?.GetAttribute("value");

  private static string? LinkSaying(Page page, string words) =>
    page.Document.QuerySelectorAll("a[href]")
      .FirstOrDefault(link => link.TextContent.Trim() == words)
      ?.GetAttribute("href");
}
