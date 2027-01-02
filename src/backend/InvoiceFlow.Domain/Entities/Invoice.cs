using InvoiceFlow.Domain.Enums;

namespace InvoiceFlow.Domain.Entities;

public class Invoice
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Guid? SupplierId { get; set; }
    public InvoiceStatus Status { get; set; } = InvoiceStatus.Uploaded;

    public required string OriginalFileName { get; set; }
    public required string BlobStoragePath { get; set; }

    public string? InvoiceNumber { get; set; }
    public DateOnly? InvoiceDate { get; set; }
    public DateOnly? DueDate { get; set; }

    public string Currency { get; set; } = "AUD";
    public decimal? Subtotal { get; set; }
    public decimal? GstAmount { get; set; }
    public decimal? TotalAmount { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public byte[] RowVersion { get; set; } = [];

    public Company? Company { get; set; }
    public Supplier? Supplier { get; set; }
    public List<InvoiceItem> Items { get; } = [];
}
