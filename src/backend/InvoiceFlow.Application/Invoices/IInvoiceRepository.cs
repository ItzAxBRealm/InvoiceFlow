using InvoiceFlow.Domain.Entities;

namespace InvoiceFlow.Application.Invoices;

public interface IInvoiceRepository
{
    Task<List<Invoice>> ListAsync(Guid companyId, CancellationToken cancellationToken);
    Task AddAsync(Invoice invoice, CancellationToken cancellationToken);
}
