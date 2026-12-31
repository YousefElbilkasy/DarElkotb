using System.Net;
using DarElkotb.Tests.Infrastructure;
using Microsoft.Data.SqlClient;

namespace DarElkotb.Tests;

/// <summary>What holds for Categories, Publishers and Authors alike. Each has a class that runs these.</summary>
public abstract class CatalogueListTests(StoreApp app)
{
  private const string Required = "هذا الحقل مطلوب";
  private const string NameTooLong = "الحد المسموح به 250 حرف";
  private const string StillHasBooks = "لا يمكن حذف";
  private const int ForeignKeyViolation = 547;
  private const int MissingId = 987_654;

  protected StoreApp App => app;

  /// <summary>The address of the list, such as /Categories.</summary>
  protected abstract string List { get; }

  /// <summary>The name <see cref="StoreState.AddBookAsync"/> gives the one it creates for a Book.</summary>
  protected abstract string NameUsedBy(string bookTitle);

  protected abstract Task DeleteFromDatabaseAsync(int id);

  [Fact]
  public async Task An_Admin_adds_one_and_sees_it_in_the_list()
  {
    var admin = await app.SignInAdminAsync();
    var name = NewName();

    var page = await AddAsync(admin, name);

    Assert.Equal(List, page.Path);
    Assert.NotNull(page.Entry(name));
    Assert.True((await admin.OpenAsync("/")).Has($"a[href='{List}']"), "The Admin menu does not link to the list");
  }

  [Fact]
  public async Task A_new_one_can_be_chosen_when_adding_or_editing_a_Book()
  {
    var admin = await app.SignInAdminAsync();
    var name = NewName();
    var book = await app.Store.AddBookAsync(NewName());

    await AddAsync(admin, name);

    foreach (var form in new[] { "/Books/Add", $"/Books/Edit/{book}" })
    {
      var page = await admin.OpenAsync(form);

      Assert.Contains(page.Document.QuerySelectorAll("select option"), option => option.TextContent == name);
    }
  }

  [Fact]
  public async Task An_Admin_edits_one()
  {
    var admin = await app.SignInAdminAsync();
    var (name, newName) = (NewName(), NewName());
    await AddAsync(admin, name);
    var edit = $"{List}/Edit/{await admin.IdOfAsync(List, name)}";

    Assert.Equal(name, (await admin.OpenAsync(edit)).ValueOf("Name"));
    var page = await admin.SubmitAsync(edit, new() { ["Name"] = newName });

    Assert.Equal(List, page.Path);
    Assert.NotNull(page.Entry(newName));
    Assert.Null(page.Entry(name));
  }

  [Theory]
  [InlineData("")]
  [InlineData("   ")]
  public async Task A_missing_name_is_refused_beside_the_field(string typed)
  {
    var admin = await app.SignInAdminAsync();
    var name = NewName();
    await AddAsync(admin, name);
    var edit = $"{List}/Edit/{await admin.IdOfAsync(List, name)}";
    var entriesBefore = await CountEntriesAsync(admin);

    foreach (var form in new[] { $"{List}/Add", edit })
    {
      var page = await admin.SubmitAsync(form, new() { ["Name"] = typed });

      Assert.Equal(form, page.Path);
      Assert.Equal(Required, page.ErrorFor("Name"));
    }

    Assert.Equal(entriesBefore, await CountEntriesAsync(admin));
    Assert.NotNull((await admin.OpenAsync(List)).Entry(name));
  }

  [Fact]
  public async Task An_overlong_name_is_refused_and_stays_in_the_form()
  {
    var admin = await app.SignInAdminAsync();
    var typed = NewName().PadRight(251, 'ب');

    var page = await AddAsync(admin, typed);

    Assert.Equal($"{List}/Add", page.Path);
    Assert.Equal(NameTooLong, page.ErrorFor("Name"));
    Assert.Equal(typed, page.ValueOf("Name"));
    Assert.Null((await admin.OpenAsync(List)).Entry(typed));
    Assert.Equal(List, (await AddAsync(admin, typed[..250])).Path);
  }

  [Fact]
  public async Task Deleting_one_with_no_Books_works_after_asking_for_confirmation()
  {
    var admin = await app.SignInAdminAsync();
    var name = NewName();
    await AddAsync(admin, name);
    var delete = $"{List}/Delete/{await admin.IdOfAsync(List, name)}";

    var question = await admin.OpenAsync(delete);
    Assert.Contains(name, question.Text);
    Assert.NotNull((await admin.OpenAsync(List)).Entry(name));

    var page = await admin.SubmitAsync(delete, []);

    Assert.Equal(List, page.Path);
    Assert.Null(page.Entry(name));
  }

  [Fact]
  public async Task Deleting_one_that_has_Books_is_refused_and_nothing_is_deleted()
  {
    var admin = await app.SignInAdminAsync();
    var title = NewName();
    var book = await app.Store.AddBookAsync(title);
    var delete = $"{List}/Delete/{await admin.IdOfAsync(List, NameUsedBy(title))}";

    var page = await admin.SubmitAsync(delete, []);

    Assert.Equal(HttpStatusCode.OK, page.Status);
    Assert.Contains(StillHasBooks, page.Text);
    Assert.NotNull((await admin.OpenAsync(List)).Entry(NameUsedBy(title)));
    Assert.Equal(HttpStatusCode.OK, (await admin.OpenAsync($"/Books/Details/{book}")).Status);
  }

  [Fact]
  public async Task The_database_itself_refuses_to_delete_one_that_has_Books()
  {
    var admin = await app.SignInAdminAsync();
    var title = NewName();
    var book = await app.Store.AddBookAsync(title);
    var id = await admin.IdOfAsync(List, NameUsedBy(title));

    var refusal = await Assert.ThrowsAsync<SqlException>(() => DeleteFromDatabaseAsync(id));

    Assert.Equal(ForeignKeyViolation, refusal.Number);
    Assert.Equal(HttpStatusCode.OK, (await admin.OpenAsync($"/Books/Details/{book}")).Status);
  }

  [Fact]
  public async Task Editing_or_deleting_one_that_does_not_exist_answers_404()
  {
    var admin = await app.SignInAdminAsync();

    foreach (var url in new[] { $"{List}/Edit/{MissingId}", $"{List}/Delete/{MissingId}" })
    {
      Assert.Equal(HttpStatusCode.NotFound, (await admin.OpenAsync(url)).Status);
      Assert.Equal(HttpStatusCode.NotFound, (await admin.PostDirectlyAsync(url, Fields(NewName()))).StatusCode);
      // An invalid form for something that is not there is still "not there"
      Assert.Equal(HttpStatusCode.NotFound, (await admin.PostDirectlyAsync(url, Fields(""))).StatusCode);
    }
  }

  [Fact]
  public async Task Visitors_and_Customers_can_neither_open_the_pages_nor_send_their_forms()
  {
    var admin = await app.SignInAdminAsync();
    var name = NewName();
    await AddAsync(admin, name);
    var id = await admin.IdOfAsync(List, name);

    var outsiders = new[]
    {
      (Person: app.CreateVisitor(), SentTo: "/Accounts/Login"),
      (Person: await app.SignInCustomerAsync(), SentTo: "/Accounts/AccessDenied")
    };

    foreach (var (person, sentTo) in outsiders)
    {
      foreach (var url in new[] { List, $"{List}/Add", $"{List}/Edit/{id}", $"{List}/Delete/{id}" })
        Assert.Equal(sentTo, (await person.OpenAsync(url)).Path);

      foreach (var url in new[] { $"{List}/Add", $"{List}/Edit/{id}", $"{List}/Delete/{id}" })
      {
        var response = await person.PostDirectlyAsync(url, Fields($"دخيل {url}"));
        Assert.Equal(sentTo, response.RequestMessage!.RequestUri!.AbsolutePath);
        Assert.Null((await admin.OpenAsync(List)).Entry($"دخيل {url}"));
      }

      Assert.False((await person.OpenAsync("/")).Has($"a[href='{List}']"));
    }

    Assert.NotNull((await admin.OpenAsync(List)).Entry(name));
  }

  [Fact]
  public async Task A_form_sent_without_an_antiforgery_token_is_refused()
  {
    var admin = await app.SignInAdminAsync();
    var name = NewName();
    await AddAsync(admin, name);
    var id = await admin.IdOfAsync(List, name);

    foreach (var url in new[] { $"{List}/Add", $"{List}/Edit/{id}", $"{List}/Delete/{id}" })
    {
      var response = await admin.PostAsync(url, new FormUrlEncodedContent(Fields(NewName())));

      Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    Assert.NotNull((await admin.OpenAsync(List)).Entry(name));
  }

  protected Task<Page> AddAsync(HttpClient admin, string name) =>
    admin.SubmitAsync($"{List}/Add", new() { ["Name"] = name });

  protected static string NewName() => $"اسم {Guid.NewGuid():N}";

  private static Dictionary<string, string> Fields(string name) => new() { ["Name"] = name };

  private async Task<int> CountEntriesAsync(HttpClient admin) =>
    (await admin.OpenAsync(List)).Document.QuerySelectorAll("#entries > li").Length;
}
