using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using InvoiceFlow.Application.Invoices;

namespace InvoiceFlow.Infrastructure.Storage;

public class BlobInvoiceFileStorage(BlobContainerClient container) : IInvoiceFileStorage
{
    public async Task SaveAsync(string path, Stream content, CancellationToken cancellationToken)
    {
        await container.CreateIfNotExistsAsync(cancellationToken: cancellationToken);
        var options = new BlobUploadOptions { HttpHeaders = new BlobHttpHeaders { ContentType = "application/pdf" } };
        await container.GetBlobClient(path).UploadAsync(content, options, cancellationToken);
    }

    public Task DeleteAsync(string path, CancellationToken cancellationToken) =>
        container.DeleteBlobIfExistsAsync(path, cancellationToken: cancellationToken);
}
