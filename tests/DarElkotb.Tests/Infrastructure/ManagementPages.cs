using AngleSharp.Dom;

namespace DarElkotb.Tests.Infrastructure;

/// <summary>What an Admin does on the pages that manage Categories, Publishers and Authors.</summary>
public static class ManagementPages
{
  private const string TokenField = "__RequestVerificationToken";

  /// <summary>The entry with this name in a list, or null when it is not listed.</summary>
  public static IElement? Entry(this Page page, string name) =>
    page.Document.QuerySelectorAll("#entries > li")
      .SingleOrDefault(entry => entry.QuerySelector(".entry-name")!.TextContent.Trim() == name);

  /// <summary>The number in the address of the entry's edit page.</summary>
  public static async Task<int> IdOfAsync(this HttpClient admin, string list, string name)
  {
    var page = await admin.OpenAsync(list);
    var entry = page.Entry(name) ?? throw new InvalidOperationException($"{list} does not list {name}");
    var editUrl = entry.QuerySelector($"a[href^='{list}/Edit/']")!.GetAttribute("href")!;

    return int.Parse(editUrl[(editUrl.LastIndexOf('/') + 1)..]);
  }

  /// <summary>The message shown beside a field, or an empty string.</summary>
  public static string ErrorFor(this Page page, string field) =>
    page.Document.QuerySelector($"[data-valmsg-for='{field}']")?.TextContent.Trim() ?? "";

  /// <summary>What a form field holds when the page arrives.</summary>
  public static string ValueOf(this Page page, string field) =>
    page.Document.QuerySelector($"[name='{field}']") switch
    {
      AngleSharp.Html.Dom.IHtmlInputElement input => input.Value,
      AngleSharp.Html.Dom.IHtmlTextAreaElement area => area.Value,
      _ => throw new InvalidOperationException($"The page has no field named {field}")
    };

  /// <summary>
  /// Sends a form to an address without opening its page first, as someone who is not offered the
  /// form could. The antiforgery token is a real one of theirs, so only access rules stand in the way.
  /// </summary>
  public static async Task<HttpResponseMessage> PostDirectlyAsync(
    this HttpClient person, string url, Dictionary<string, string> fields)
  {
    var page = await person.OpenAsync("/Accounts/Login");
    var token = page.Document.QuerySelector($"input[name='{TokenField}']")!.GetAttribute("value")!;

    return await person.PostAsync(url, new FormUrlEncodedContent(new Dictionary<string, string>(fields)
    {
      [TokenField] = token
    }));
  }
}
