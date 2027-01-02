using InvoiceFlow.Domain.Entities;

namespace InvoiceFlow.Application.Suppliers;

public interface ISupplierRepository
{
    Task<List<Supplier>> ListAsync(Guid companyId, CancellationToken cancellationToken);
    Task AddAsync(Supplier supplier, CancellationToken cancellationToken);
}
