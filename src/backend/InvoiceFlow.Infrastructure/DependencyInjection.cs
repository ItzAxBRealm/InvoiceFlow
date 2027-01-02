using InvoiceFlow.Application.Companies;
using InvoiceFlow.Application.Suppliers;
using InvoiceFlow.Infrastructure.Persistence;
using InvoiceFlow.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace InvoiceFlow.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

        return services
            .AddDbContext<InvoiceFlowDbContext>(options => options.UseSqlServer(connectionString))
            .AddScoped<ICompanyRepository, CompanyRepository>()
            .AddScoped<ISupplierRepository, SupplierRepository>();
    }
}
