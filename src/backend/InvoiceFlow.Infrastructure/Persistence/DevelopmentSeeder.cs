using InvoiceFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace InvoiceFlow.Infrastructure.Persistence;

public static class DevelopmentSeeder
{
    private static readonly Guid DemoCompanyId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public static async Task SeedDevelopmentDataAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<InvoiceFlowDbContext>();
        if (await db.Companies.AnyAsync(c => c.Id == DemoCompanyId))
            return;

        db.Companies.Add(new Company { Id = DemoCompanyId, Name = "Demo Company", Abn = "51824753556" });
        await db.SaveChangesAsync();
    }
}
