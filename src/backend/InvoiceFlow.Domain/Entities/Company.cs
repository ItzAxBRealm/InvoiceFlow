namespace InvoiceFlow.Domain.Entities;

public class Company
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Abn { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public List<Supplier> Suppliers { get; } = [];
    public List<Invoice> Invoices { get; } = [];
}
