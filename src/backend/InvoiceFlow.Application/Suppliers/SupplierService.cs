using InvoiceFlow.Application.Companies;
using InvoiceFlow.Domain.Entities;
using InvoiceFlow.Domain.Validation;

namespace InvoiceFlow.Application.Suppliers;

public class SupplierService(ICompanyRepository companies, ISupplierRepository repository)
{
    public async Task<List<SupplierResponse>?> ListAsync(Guid companyId, CancellationToken cancellationToken)
    {
        if (!await companies.ExistsAsync(companyId, cancellationToken))
            return null;

        var suppliers = await repository.ListAsync(companyId, cancellationToken);
        return suppliers.Select(ToResponse).ToList();
    }

    public async Task<SupplierResponse?> CreateAsync(Guid companyId, CreateSupplierRequest request, CancellationToken cancellationToken)
    {
        if (!await companies.ExistsAsync(companyId, cancellationToken))
            return null;

        var supplier = new Supplier
        {
            CompanyId = companyId,
            Name = request.Name.Trim(),
            Abn = Abn.Normalise(request.Abn),
            Email = request.Email?.Trim()
        };
        await repository.AddAsync(supplier, cancellationToken);
        return ToResponse(supplier);
    }

    private static SupplierResponse ToResponse(Supplier supplier) =>
        new(supplier.Id, supplier.Name, supplier.Abn, supplier.Email, supplier.CreatedAt);
}
