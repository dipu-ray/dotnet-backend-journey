
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace SalesManagement.Tests.Infrastructure;

public abstract class IntegrationTestBase : IAsyncLifetime
{
    protected CustomWebApplicationFactory Factory { get; private set; } = null!;

    protected HttpClient Client { get; private set; } = null!;

    private readonly string _databaseName =
        $"SalesManagement_IntegrationTests_{Guid.NewGuid():N}";

    public async Task InitializeAsync()
    {
        Factory = new CustomWebApplicationFactory(_databaseName);

        Client = Factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

        await IntegrationTestDatabase.InitializeAsync(Factory);
    }

    public async Task DisposeAsync()
    {
        Client?.Dispose();

        if (Factory != null)
        {
            await IntegrationTestDatabase.DeleteAsync(Factory);
            await Factory.DisposeAsync();
        }
    }
}
