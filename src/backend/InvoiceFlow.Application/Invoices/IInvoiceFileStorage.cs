namespace InvoiceFlow.Application.Invoices;

public interface IInvoiceFileStorage
{
    Task SaveAsync(string path, Stream content, CancellationToken cancellationToken);
    Task DeleteAsync(string path, CancellationToken cancellationToken);
}
