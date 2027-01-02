using InvoiceFlow.Application.Suppliers;
using InvoiceFlow.Domain.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace InvoiceFlow.Infrastructure.Persistence.Repositories;

public class SupplierRepository(InvoiceFlowDbContext db) : ISupplierRepository
{
    private const int UniqueIndexViolation = 2601;

    public Task<List<Supplier>> ListAsync(Guid companyId, CancellationToken cancellationToken) =>
        db.Suppliers.AsNoTracking()
            .Where(s => s.CompanyId == companyId)
            .OrderBy(s => s.Name)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(Supplier supplier, CancellationToken cancellationToken)
    {
        db.Suppliers.Add(supplier);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: UniqueIndexViolation })
        {
            throw new DuplicateSupplierAbnException(exception);
        }
    }
}
