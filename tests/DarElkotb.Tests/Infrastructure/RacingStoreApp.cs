using System.Data.Common;
using DarElkotb.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace DarElkotb.Tests.Infrastructure;

/// <summary>
/// A store where something can happen just before the application deletes, as another
/// person's request could. It has a database of its own, like <see cref="StoreApp"/>.
/// </summary>
public class RacingStoreApp : StoreApp
{
  private readonly BeforeDeleteInterceptor _interceptor = new();

  /// <summary>Runs the action once, after the application's checks and before its next DELETE.</summary>
  public void BeforeNextDelete(Func<Task> action) => _interceptor.Action = action;

  protected override void ConfigureWebHost(IWebHostBuilder builder)
  {
    base.ConfigureWebHost(builder);
    builder.ConfigureTestServices(services => services.ConfigureDbContext<ApplicationDbContext>(
      options => options.AddInterceptors(_interceptor)));
  }

  private class BeforeDeleteInterceptor : DbCommandInterceptor
  {
    private Func<Task>? _action;

    public Func<Task> Action
    {
      set => _action = value;
    }

    public override async ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
      DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result,
      CancellationToken cancellationToken = default)
    {
      if (command.CommandText.Contains("DELETE FROM") && Interlocked.Exchange(ref _action, null) is { } action)
        await action();

      return result;
    }
  }
}
