using DarElkotb.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DarElkotb.Tests.Infrastructure;

/// <summary>
/// The whole application running in memory, on a SQL Server database that exists only for this run.
/// </summary>
public class StoreApp : WebApplicationFactory<Program>, IAsyncLifetime
{
  // Set this to use another server, as CI does. It names a server, never a database.
  private const string ServerVariable = "DARELKOTB_TEST_SQLSERVER";
  private const string LocalDb = @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true";

  private readonly string _connectionString = new SqlConnectionStringBuilder(
    Environment.GetEnvironmentVariable(ServerVariable) ?? LocalDb)
  {
    InitialCatalog = $"DarElkotb_Tests_{Guid.NewGuid():N}"
  }.ConnectionString;

  private readonly string _adminEmail = "admin@example.test";
  private readonly string _adminPassword = NewPassword();

  public static Uri Address { get; } = new("https://localhost");

  public StoreState Store => new(Services);

  /// <summary>Someone who is not signed in.</summary>
  public HttpClient CreateVisitor() =>
    CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = Address });

  /// <summary>A new account, registered and signed in through the Register page.</summary>
  public async Task<HttpClient> SignInCustomerAsync()
  {
    var client = CreateVisitor();
    var password = NewPassword();

    var page = await client.SubmitAsync("/Accounts/Register", new()
    {
      ["Email"] = $"customer-{Guid.NewGuid():N}@example.test",
      ["Password"] = password,
      ["ConfirmPassword"] = password
    });

    return EnsureSignedIn(client, page);
  }

  public async Task<HttpClient> SignInAdminAsync()
  {
    var client = CreateVisitor();

    var page = await client.SubmitAsync("/Accounts/Login", new()
    {
      ["Email"] = _adminEmail,
      ["Password"] = _adminPassword
    });

    return EnsureSignedIn(client, page);
  }

  protected override void ConfigureWebHost(IWebHostBuilder builder)
  {
    // Only the Development environment loads user secrets, so the developer's database is out of reach
    builder.UseEnvironment("Testing");
    builder.UseSetting("ConnectionStrings:DefaultConnection", _connectionString);
    builder.UseSetting("AdminUser:Email", _adminEmail);
    builder.UseSetting("AdminUser:Password", _adminPassword);
    builder.UseSetting("Logging:LogLevel:Default", "Warning");
  }

  // Starting the application creates, migrates and seeds the database
  public Task InitializeAsync()
  {
    _ = Services;
    return Task.CompletedTask;
  }

  async Task IAsyncLifetime.DisposeAsync()
  {
    await DisposeAsync();

    // A context of its own, so the database is removed even if the application failed to start
    var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlServer(_connectionString).Options;
    await using var context = new ApplicationDbContext(options);
    await context.Database.EnsureDeletedAsync();
  }

  private static HttpClient EnsureSignedIn(HttpClient client, Page page) =>
    page.Has("a[href='/Accounts/SignOut']")
      ? client
      : throw new InvalidOperationException($"Signing in failed: {page.Text}");

  private static string NewPassword() => $"Test-{Guid.NewGuid():N}";
}

// Every test class joins this collection: they share one application and run one at a time
[CollectionDefinition(Name)]
public class StoreCollection : ICollectionFixture<StoreApp>
{
  public const string Name = "Store";
}
