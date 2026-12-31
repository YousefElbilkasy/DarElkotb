using System.Data.Common;
using DarElkotb.Data;
using DarElkotb.Settings;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace DarElkotb.Tests.Infrastructure;

/// <summary>
/// A store where something can happen just before the application writes, as another
/// person's request could. It has a database of its own, like <see cref="StoreApp"/>,
/// and keeps uploaded covers in a temporary folder.
/// </summary>
public class RacingStoreApp : StoreApp
{
  private readonly BeforeStatementInterceptor _interceptor = new();
  private readonly string _webRoot = Directory.CreateTempSubdirectory("DarElkotb_Tests_").FullName;

  private string CoverFolder => Path.Combine(_webRoot, ImageFolderSettings.ImageFolder);

  /// <summary>The names of the cover files that have been uploaded and not removed.</summary>
  public string[] UploadedCovers() => [.. Directory.GetFiles(CoverFolder).Order()];

  /// <summary>
  /// Runs the action once, just before the application next sends a statement containing
  /// <paramref name="statement"/>, such as "DELETE FROM": that is after all of its checks.
  /// </summary>
  public void BeforeNext(string statement, Func<Task> action) => _interceptor.Arm(statement, action);

  protected override void ConfigureWebHost(IWebHostBuilder builder)
  {
    base.ConfigureWebHost(builder);
    Directory.CreateDirectory(CoverFolder);
    builder.UseWebRoot(_webRoot);
    builder.ConfigureTestServices(services => services.ConfigureDbContext<ApplicationDbContext>(
      options => options.AddInterceptors(_interceptor)));
  }

  public override async ValueTask DisposeAsync()
  {
    await base.DisposeAsync();
    if (Directory.Exists(_webRoot))
      Directory.Delete(_webRoot, recursive: true);
  }

  private class BeforeStatementInterceptor : DbCommandInterceptor
  {
    private (string Statement, Func<Task> Action)? _next;

    public void Arm(string statement, Func<Task> action) => _next = (statement, action);

    public override async ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
      DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result,
      CancellationToken cancellationToken = default)
    {
      if (_next is { } next && command.CommandText.Contains(next.Statement))
      {
        _next = null;
        await next.Action();
      }

      return result;
    }
  }
}
