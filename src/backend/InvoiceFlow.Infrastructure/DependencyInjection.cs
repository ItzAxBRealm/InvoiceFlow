using Azure.Storage.Blobs;
using InvoiceFlow.Application.Companies;
using InvoiceFlow.Application.Invoices;
using InvoiceFlow.Application.Suppliers;
using InvoiceFlow.Infrastructure.Persistence;
using InvoiceFlow.Infrastructure.Persistence.Repositories;
using InvoiceFlow.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace InvoiceFlow.Infrastructure;

public static class DependencyInjection
{
    private const string InvoiceContainerName = "invoices";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var databaseConnection = configuration.GetRequiredConnectionString("DefaultConnection");
        var storageConnection = configuration.GetRequiredConnectionString("BlobStorage");

        return services
            .AddDbContext<InvoiceFlowDbContext>(options => options.UseSqlServer(databaseConnection))
            .AddSingleton(_ => new BlobContainerClient(storageConnection, InvoiceContainerName, new BlobClientOptions { Retry = { MaxRetries = 2 } }))
            .AddSingleton<IInvoiceFileStorage, BlobInvoiceFileStorage>()
            .AddScoped<ICompanyRepository, CompanyRepository>()
            .AddScoped<ISupplierRepository, SupplierRepository>()
            .AddScoped<IInvoiceRepository, InvoiceRepository>();
    }

    private static string GetRequiredConnectionString(this IConfiguration configuration, string name) =>
        configuration.GetConnectionString(name)
            ?? throw new InvalidOperationException($"Connection string '{name}' is not configured.");
}
