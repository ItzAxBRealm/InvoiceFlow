namespace InvoiceFlow.Application.Companies;

public interface ICompanyRepository
{
    Task<bool> ExistsAsync(Guid companyId, CancellationToken cancellationToken);
}
