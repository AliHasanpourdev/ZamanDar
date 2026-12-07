using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ZamanDar.Application.FunctionalTests;

[SetUpFixture]
public class FunctionalTestSetup
{
    internal static IServiceScopeFactory ScopeFactory { get; private set; } = null!;
    internal static DatabaseResetter? DbResetter { get; private set; }

    private static WebApiFactory? _factory;

    internal static HttpClient CreateClient() => _factory!.CreateClient(new()
    {
        AllowAutoRedirect = false,
        BaseAddress = new Uri("https://localhost")
    });

    [OneTimeSetUp]
    public async Task OneTimeSetUp()
    {
        var connectionString = GetConnectionString();

        _factory = new WebApiFactory(connectionString);
        ScopeFactory = _factory.Services.GetRequiredService<IServiceScopeFactory>();
        DbResetter = await DatabaseResetter.CreateAsync(connectionString);
    }

    [OneTimeTearDown]
    public async Task OneTimeTearDown()
    {
        if (DbResetter is not null) await DbResetter.DisposeAsync();
        if (_factory is not null) await _factory.DisposeAsync();
    }

    private static string GetConnectionString()
    {
        // appsettings.Local.json is developer-specific and git-ignored; it overrides the shared
        // template so real credentials never end up in source control.
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Local.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        return configuration.GetConnectionString(Services.Database)
            ?? throw new InvalidOperationException(
                $"Connection string '{Services.Database}' is not configured. Set it in " +
                "tests/Application.FunctionalTests/appsettings.Local.json (git-ignored) or through the " +
                $"ConnectionStrings__{Services.Database} environment variable.");
    }
}
