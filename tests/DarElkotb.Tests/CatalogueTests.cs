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
  public async Task Searching_finds_Books_whose_title_contains_the_text()
  {
    await app.Store.ClearBooksAsync();
    await app.Store.AddBookAsync("أطلس النجوم", author: "سلمى");
    await app.Store.AddBookAsync("أنهار العالم", author: "كريم");

    var page = await OpenCatalogueAsync(search: "النجوم");

    Assert.Equal(["أطلس النجوم"], Titles(page));
  }

  [Fact]
  public async Task Searching_finds_Books_whose_Author_contains_the_text()
  {
    await app.Store.ClearBooksAsync();
    await app.Store.AddBookAsync("أطلس النجوم", author: "سلمى حسن");
    await app.Store.AddBookAsync("أنهار العالم", author: "كريم عادل");

    var page = await OpenCatalogueAsync(search: "عادل");

    Assert.Equal(["أنهار العالم"], Titles(page));
  }

  [Fact]
  public async Task The_Category_filter_and_the_search_work_together()
  {
    await app.Store.ClearBooksAsync();
    await app.Store.AddBookAsync("أطلس النجوم", category: "فلك");
    await app.Store.AddBookAsync("رصد الكواكب", category: "فلك");
    await app.Store.AddBookAsync("أطلس الأنهار", category: "جغرافيا");
    var astronomy = CategoryValue(await OpenCatalogueAsync(), "فلك");

    var page = await OpenCatalogueAsync(search: "أطلس", categoryId: astronomy);

    Assert.Equal(["أطلس النجوم"], Titles(page));
  }

  [Fact]
  public async Task The_search_form_keeps_what_the_Visitor_typed()
  {
    var page = await OpenCatalogueAsync(search: "أطلس النجوم");

    var box = page.Document.QuerySelector("form[method=get][action='/Books'] input[name=search]");
    Assert.Equal("أطلس النجوم", box?.GetAttribute("value"));
  }

  [Fact]
  public async Task Spaces_around_the_searched_text_are_ignored()
  {
    await app.Store.ClearBooksAsync();
    await app.Store.AddBookAsync("أطلس النجوم");
    await app.Store.AddBookAsync("أنهار العالم");

    var page = await OpenCatalogueAsync(search: "  النجوم  ");

    Assert.Equal(["أطلس النجوم"], Titles(page));
  }

  [Theory]
  [InlineData("")]
  [InlineData("   ")]
  public async Task A_blank_search_shows_every_Book(string blank)
  {
    await app.Store.ClearBooksAsync();
    await app.Store.AddBookAsync("أطلس النجوم");
    await app.Store.AddBookAsync("أنهار العالم");

    var page = await OpenCatalogueAsync(search: blank);

    Assert.Equal(["أطلس النجوم", "أنهار العالم"], Titles(page));
    Assert.Null(LinkSaying(page, ShowAllBooks));
  }

  // Each of these means something to SQL LIKE; the other Book would match if it were read that way
  [Theory]
  [InlineData("%", "خصم 50% اليوم", "علم الفلك")]
  [InlineData("_", "ملف_العلوم", "علم الفلك")]
  [InlineData("[1]", "مجموعة [1]", "طبعة 1")]
  public async Task Searched_text_is_taken_as_plain_text(string search, string matching, string other)
  {
    await app.Store.ClearBooksAsync();
    await app.Store.AddBookAsync(matching);
    await app.Store.AddBookAsync(other);

    var page = await OpenCatalogueAsync(search: search);

    Assert.Equal([matching], Titles(page));
  }

  [Fact]
  public async Task A_search_with_no_matches_says_so()
  {
    await app.Store.ClearBooksAsync();
    await app.Store.AddBookAsync("أطلس النجوم");

    var page = await OpenCatalogueAsync(search: "كيمياء");

    Assert.Empty(Titles(page));
    Assert.Contains(NoMatches, page.Text);
    Assert.DoesNotContain(EmptyStore, page.Text);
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
