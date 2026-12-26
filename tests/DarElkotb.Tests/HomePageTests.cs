using System.Net;
using DarElkotb.Tests.Infrastructure;

namespace DarElkotb.Tests;

[Collection(StoreCollection.Name)]
public class HomePageTests(StoreApp app)
{
  private const string NoBooksMessage = "لا توجد كتب معروضة للبيع حاليًا";

  [Fact]
  public async Task A_Visitor_sees_a_Book_on_sale_on_the_home_page()
  {
    await app.Store.ClearBooksAsync();
    await app.Store.AddBookAsync("كتاب في علم الفلك", price: 145);

    var page = await app.CreateVisitor().OpenAsync("/");

    Assert.Equal(HttpStatusCode.OK, page.Status);
    Assert.Contains("كتاب في علم الفلك", page.Text);
    Assert.Contains("مؤلف كتاب في علم الفلك", page.Text);
    Assert.Contains("145", page.Text);
  }

  [Fact]
  public async Task The_home_page_opens_when_no_Book_is_on_sale()
  {
    await app.Store.ClearBooksAsync();

    var page = await app.CreateVisitor().OpenAsync("/");

    Assert.Equal(HttpStatusCode.OK, page.Status);
    Assert.Contains(NoBooksMessage, page.Text);
    // Bootstrap's d-none hides an element on narrow screens, so no such element may hold the message
    Assert.DoesNotContain(page.Document.QuerySelectorAll(".d-none"), hidden => hidden.TextContent.Contains(NoBooksMessage));
  }
}
