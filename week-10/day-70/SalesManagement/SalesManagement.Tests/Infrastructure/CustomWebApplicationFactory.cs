
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SalesManagement.DAL.Data;

namespace SalesManagement.Tests.Infrastructure;

public class CustomWebApplicationFactory
    : WebApplicationFactory<Program>
{
    private readonly string _databaseName;

    public CustomWebApplicationFactory(string databaseName)
    {
        _databaseName = databaseName;
    }

    public string TestConnectionString =>
        $"Server=(localdb)\\MSSQLLocalDB;" +
        $"Database={_databaseName};" +
        "Trusted_Connection=True;" +
        "TrustServerCertificate=True;";

    protected override void ConfigureWebHost(
        IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<ApplicationDbContext>();

            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();

            services.RemoveAll<
                IDbContextOptionsConfiguration<ApplicationDbContext>>();

            services.AddDbContext<ApplicationDbContext>(
                options =>
                    options.UseSqlServer(TestConnectionString));
        });
    }
}
