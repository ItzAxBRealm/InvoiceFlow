using InvoiceFlow.Application.Companies;
using InvoiceFlow.Domain.Entities;

namespace InvoiceFlow.Application.Invoices;

public class InvoiceService(ICompanyRepository companies, IInvoiceRepository repository, IInvoiceFileStorage storage)
{
    private const int MaxFileSizeInMegabytes = 10;
    private const int MaxFileNameLength = 260;
    private static readonly byte[] PdfSignature = "%PDF-"u8.ToArray();

    public async Task<List<InvoiceResponse>?> ListAsync(Guid companyId, CancellationToken cancellationToken)
    {
        if (!await companies.ExistsAsync(companyId, cancellationToken))
            return null;

        var invoices = await repository.ListAsync(companyId, cancellationToken);
        return invoices.Select(ToResponse).ToList();
    }

    public async Task<InvoiceResponse?> UploadAsync(Guid companyId, string fileName, Stream content, CancellationToken cancellationToken)
    {
        if (!await companies.ExistsAsync(companyId, cancellationToken))
            return null;

        var originalFileName = fileName[(fileName.LastIndexOfAny(['/', '\\']) + 1)..];
        await ValidateAsync(originalFileName, content, cancellationToken);

        var invoice = new Invoice
        {
            CompanyId = companyId,
            OriginalFileName = originalFileName,
            BlobStoragePath = $"{companyId}/{Guid.NewGuid()}.pdf"
        };
        await storage.SaveAsync(invoice.BlobStoragePath, content, cancellationToken);
        try
        {
            await repository.AddAsync(invoice, cancellationToken);
        }
        catch
        {
            await storage.DeleteAsync(invoice.BlobStoragePath, CancellationToken.None);
            throw;
        }
        return ToResponse(invoice);
    }

    private static async Task ValidateAsync(string fileName, Stream content, CancellationToken cancellationToken)
    {
        if (fileName.Length > MaxFileNameLength)
            throw new InvalidInvoiceFileException($"The file name must be {MaxFileNameLength} characters or fewer.");
        if (content.Length > MaxFileSizeInMegabytes * 1024 * 1024)
            throw new InvalidInvoiceFileException($"The file must be {MaxFileSizeInMegabytes} MB or smaller.");

        var header = new byte[PdfSignature.Length];
        await content.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, cancellationToken);
        content.Position = 0;
        if (!header.SequenceEqual(PdfSignature))
            throw new InvalidInvoiceFileException("The file must be a PDF.");
    }

    private static InvoiceResponse ToResponse(Invoice invoice) =>
        new(invoice.Id, invoice.OriginalFileName, invoice.Status, invoice.CreatedAt);
}
