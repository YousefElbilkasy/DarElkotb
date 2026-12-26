using DarElkotb.Tests.Infrastructure;

namespace DarElkotb.Tests;

[Collection(StoreCollection.Name)]
public class AccessTests(StoreApp app)
{
  private const string AddBookPage = "/Books/Add";

  [Fact]
  public async Task A_Visitor_is_sent_to_sign_in_before_managing_Books()
  {
    var page = await app.CreateVisitor().OpenAsync(AddBookPage);

    Assert.Equal("/Accounts/Login", page.Path);
  }

  [Fact]
  public async Task A_Customer_may_not_manage_Books()
  {
    var customer = await app.SignInCustomerAsync();

    var page = await customer.OpenAsync(AddBookPage);

    Assert.Equal("/Accounts/AccessDenied", page.Path);
    Assert.False((await customer.OpenAsync("/")).Has($"a[href='{AddBookPage}']"));
  }

  [Fact]
  public async Task An_Admin_is_offered_Book_management_and_can_open_it()
  {
    var admin = await app.SignInAdminAsync();

    var page = await admin.OpenAsync(AddBookPage);

    Assert.Equal(AddBookPage, page.Path);
    Assert.True(page.Has($"form[action='{AddBookPage}']"));
    Assert.True((await admin.OpenAsync("/")).Has($"a[href='{AddBookPage}']"));
  }
}
