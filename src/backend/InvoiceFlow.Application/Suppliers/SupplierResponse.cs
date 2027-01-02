namespace InvoiceFlow.Application.Suppliers;

public record SupplierResponse(Guid Id, string Name, string? Abn, string? Email, DateTimeOffset CreatedAt);
