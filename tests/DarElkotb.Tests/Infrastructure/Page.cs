using System.Net;
using AngleSharp.Html.Dom;
using AngleSharp.Html.Parser;

namespace DarElkotb.Tests.Infrastructure;

/// <summary>A response as the person who asked for it sees it, after any redirects.</summary>
public record Page(HttpStatusCode Status, string Path, IHtmlDocument Document)
{
  public string Text => Document.Body?.TextContent ?? string.Empty;

  /// <summary>Everything that was sent, including the head, with Arabic letters readable.</summary>
  public string Source => Document.DocumentElement.OuterHtml;

  public bool Has(string selector) => Document.QuerySelector(selector) is not null;
}

public static class PageExtensions
{
  public static async Task<Page> OpenAsync(this HttpClient client, string url) =>
    await ReadAsync(await client.GetAsync(url));

  /// <summary>
  /// Fills and sends the form on the page at <paramref name="url"/> whose action is
  /// <paramref name="action"/> (the same address unless given), keeping its hidden fields
  /// such as the antiforgery token.
  /// </summary>
  public static async Task<Page> SubmitAsync(
    this HttpClient client, string url, Dictionary<string, string> fields, string? action = null)
  {
    action ??= url;

    var page = await client.OpenAsync(url);
    var form = page.Document.QuerySelector($"form[action='{action}']")
      ?? throw new InvalidOperationException($"{url} has no form that sends to {action}");

    var values = form.QuerySelectorAll("input[type=hidden]")
      .Cast<IHtmlInputElement>()
      .ToDictionary(input => input.Name!, input => input.Value);

    foreach (var (name, value) in fields)
      values[name] = value;

    return await ReadAsync(await client.PostAsync(action, new FormUrlEncodedContent(values)));
  }

  private static async Task<Page> ReadAsync(HttpResponseMessage response)
  {
    var document = await new HtmlParser().ParseDocumentAsync(await response.Content.ReadAsStringAsync());

    return new Page(response.StatusCode, response.RequestMessage!.RequestUri!.AbsolutePath, document);
  }
}
