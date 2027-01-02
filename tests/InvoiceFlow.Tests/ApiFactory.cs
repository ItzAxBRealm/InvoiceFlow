using InvoiceFlow.Application.Invoices;
using InvoiceFlow.Domain.Entities;
using InvoiceFlow.Infrastructure.Persistence;
using InvoiceFlow.Tests;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

[assembly: AssemblyFixture(typeof(ApiFactory))]

namespace InvoiceFlow.Tests;

public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly string _connectionString =
        $@"Server=(localdb)\MSSQLLocalDB;Database=InvoiceFlow_Tests_{Guid.NewGuid():N};Trusted_Connection=True";

    public InMemoryInvoiceFileStorage FileStorage { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:DefaultConnection", _connectionString);
        builder.UseSetting("ConnectionStrings:BlobStorage", "UseDevelopmentStorage=true");
        builder.UseSetting("Logging:LogLevel:Microsoft.EntityFrameworkCore", "None");
        builder.ConfigureTestServices(services => services.AddSingleton<IInvoiceFileStorage>(FileStorage));
    }

    public InvoiceFlowDbContext CreateDbContext() =>
        new(new DbContextOptionsBuilder<InvoiceFlowDbContext>().UseSqlServer(_connectionString).Options);

    public async Task<Guid> CreateCompanyAsync()
    {
        await using var db = CreateDbContext();
        var company = new Company { Name = "Test Company", Abn = "51824753556" };
        db.Add(company);
        await db.SaveChangesAsync();
        return company.Id;
    }

    public async ValueTask InitializeAsync()
    {
        await using var db = CreateDbContext();
        await db.Database.MigrateAsync();
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await using var db = CreateDbContext();
        await db.Database.EnsureDeletedAsync();
        GC.SuppressFinalize(this);
    }
}
