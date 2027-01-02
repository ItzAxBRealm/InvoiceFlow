using InvoiceFlow.Application.Invoices;
using InvoiceFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InvoiceFlow.Infrastructure.Persistence.Repositories;

public class InvoiceRepository(InvoiceFlowDbContext db) : IInvoiceRepository
{
    public Task<List<Invoice>> ListAsync(Guid companyId, CancellationToken cancellationToken) =>
        db.Invoices.AsNoTracking()
            .Where(i => i.CompanyId == companyId)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        db.Invoices.Add(invoice);
        await db.SaveChangesAsync(cancellationToken);
    }
}
