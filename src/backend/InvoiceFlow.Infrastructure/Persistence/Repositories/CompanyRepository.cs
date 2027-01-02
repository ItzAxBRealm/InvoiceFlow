using InvoiceFlow.Application.Companies;
using Microsoft.EntityFrameworkCore;

namespace InvoiceFlow.Infrastructure.Persistence.Repositories;

public class CompanyRepository(InvoiceFlowDbContext db) : ICompanyRepository
{
    public Task<bool> ExistsAsync(Guid companyId, CancellationToken cancellationToken) =>
        db.Companies.AnyAsync(c => c.Id == companyId, cancellationToken);
}
