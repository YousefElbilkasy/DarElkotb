using System.Net;
using AngleSharp.Html.Dom;
using AngleSharp.Html.Parser;
using DarElkotb.Models;
using DarElkotb.Tests.Infrastructure;

namespace DarElkotb.Tests;

/// <summary>Saving a Book under something that was deleted after the form was opened.</summary>
[Collection(StoreCollection.Name)]
public class BookFormTests(RacingStoreApp app) : IClassFixture<RacingStoreApp>
{
  private const string NoLongerThere = "لم يعد موجودًا";
  private const string AddForm = "/Books/Add";

  private static readonly Dictionary<string, string> Lists = new()
  {
    ["AuthorId"] = "/Authors",
    ["PublisherId"] = "/Publishers",
    ["CategoryId"] = "/Categories"
  };

  /// <summary>Each choice on the form, deleted before the form is sent and while it is being saved.</summary>
  public static TheoryData<string, bool> Deletions => new()
  {
    { "AuthorId", false }, { "AuthorId", true },
    { "PublisherId", false }, { "PublisherId", true },
    { "CategoryId", false }, { "CategoryId", true }
  };

  [Theory]
  [MemberData(nameof(Deletions))]
  public async Task Adding_a_Book_brings_the_form_back_when_a_choice_was_deleted(string field, bool whileSaving)
  {
    var admin = await app.SignInAdminAsync();
    var choices = await AddChoicesAsync(admin);
    var opened = await admin.OpenAsync(AddForm);
    var title = NewTitle();
    var covers = app.UploadedCovers();

    await DeleteAsync(field, choices[field], whileSaving ? "INSERT INTO [Books]" : null);
    var page = await SubmitWithCoverAsync(admin, opened, AddForm, Typed(title, choices));

    AssertBroughtBack(page, AddForm, field, title, choices);
    Assert.Equal(covers, app.UploadedCovers());
    Assert.DoesNotContain(title, (await admin.OpenAsync("/Books")).Text);
  }

  [Theory]
  [MemberData(nameof(Deletions))]
  public async Task Editing_a_Book_brings_the_form_back_when_a_choice_was_deleted(string field, bool whileSaving)
  {
    var admin = await app.SignInAdminAsync();
    var oldTitle = NewTitle();
    var edit = $"/Books/Edit/{await app.Store.AddBookAsync(oldTitle)}";
    var choices = await AddChoicesAsync(admin);
    var opened = await admin.OpenAsync(edit);
    var title = NewTitle();
    var covers = app.UploadedCovers();

    await DeleteAsync(field, choices[field], whileSaving ? "UPDATE [Books]" : null);
    var page = await SubmitWithCoverAsync(admin, opened, edit, Typed(title, choices));

    AssertBroughtBack(page, edit, field, title, choices);
    Assert.Equal(covers, app.UploadedCovers());
    Assert.Contains(page.Document.QuerySelectorAll("img"), image => image.GetAttribute("src")!.Contains("default.svg"));
    Assert.Equal(oldTitle, (await admin.OpenAsync(edit)).ValueOf("Title"));
  }

  [Fact]
  public async Task A_Book_that_is_saved_keeps_its_cover()
  {
    var admin = await app.SignInAdminAsync();
    var choices = await AddChoicesAsync(admin);
    var opened = await admin.OpenAsync(AddForm);
    var covers = app.UploadedCovers();

    var page = await SubmitWithCoverAsync(admin, opened, AddForm, Typed(NewTitle(), choices));

    Assert.Equal("/Books", page.Path);
    Assert.Equal(covers.Length + 1, app.UploadedCovers().Length);
  }

  private static void AssertBroughtBack(
    Page page, string form, string deleted, string title, Dictionary<string, int> choices)
  {
    Assert.Equal(HttpStatusCode.OK, page.Status);
    Assert.Equal(form, page.Path);
    Assert.Equal(title, page.ValueOf("Title"));
    Assert.Equal("وصف كتبه المدير", page.ValueOf("Description"));
    Assert.Equal("123.5", page.ValueOf("Price"));
    Assert.Equal("2019-05-04", page.ValueOf("PublishDate"));

    foreach (var (field, id) in choices)
    {
      var options = page.Document.QuerySelectorAll($"select[name='{field}'] option").Cast<IHtmlOptionElement>().ToList();

      if (field == deleted)
      {
        Assert.Contains(NoLongerThere, page.ErrorFor(field));
        Assert.DoesNotContain(options, option => option.Value == id.ToString());
      }
      else
      {
        Assert.Equal("", page.ErrorFor(field));
        Assert.Contains(options, option => option.Value == id.ToString() && option.IsSelected);
      }
    }
  }

  /// <summary>A Category, Publisher and Author with no Books, by the form field that chooses each.</summary>
  private static async Task<Dictionary<string, int>> AddChoicesAsync(HttpClient admin)
  {
    var choices = new Dictionary<string, int>();
    foreach (var (field, list) in Lists)
    {
      var name = $"اسم {Guid.NewGuid():N}";
      await admin.SubmitAsync($"{list}/Add", new() { ["Name"] = name });
      choices[field] = await admin.IdOfAsync(list, name);
    }

    return choices;
  }

  /// <summary>Deletes the chosen one, now or just before the application sends the given statement.</summary>
  private async Task DeleteAsync(string field, int id, string? beforeStatement)
  {
    Func<Task> delete = field switch
    {
      "AuthorId" => () => app.Store.DeleteDirectlyAsync<Author>(id),
      "PublisherId" => () => app.Store.DeleteDirectlyAsync<Publisher>(id),
      "CategoryId" => () => app.Store.DeleteDirectlyAsync<Category>(id),
      _ => throw new ArgumentOutOfRangeException(nameof(field))
    };

    if (beforeStatement is null)
      await delete();
    else
      app.BeforeNext(beforeStatement, delete);
  }

  private static Dictionary<string, string> Typed(string title, Dictionary<string, int> choices) =>
    new(choices.ToDictionary(choice => choice.Key, choice => choice.Value.ToString()))
    {
      ["Title"] = title,
      ["Description"] = "وصف كتبه المدير",
      ["Price"] = "123.5",
      ["PublishDate"] = "2019-05-04"
    };

  /// <summary>Sends a Book form that was opened earlier, with a cover file, as the browser would.</summary>
  private static async Task<Page> SubmitWithCoverAsync(
    HttpClient admin, Page opened, string url, Dictionary<string, string> fields)
  {
    using var content = new MultipartFormDataContent();
    var form = opened.Document.QuerySelector($"form[action='{url}']")!;
    foreach (var hidden in form.QuerySelectorAll("input[type=hidden]").Cast<IHtmlInputElement>())
      content.Add(new StringContent(hidden.Value), hidden.Name!);
    foreach (var (name, value) in fields)
      content.Add(new StringContent(value), name);
    content.Add(new ByteArrayContent([1, 2, 3]), "CoverImage", "cover.jpg");

    var response = await admin.PostAsync(url, content);
    var document = await new HtmlParser().ParseDocumentAsync(await response.Content.ReadAsStringAsync());

    return new Page(response.StatusCode, response.RequestMessage!.RequestUri!.AbsolutePath, document);
  }

  private static string NewTitle() => $"كتاب {Guid.NewGuid():N}";
}
