using InvoiceFlow.Domain.Enums;

namespace InvoiceFlow.Application.Invoices;

public record InvoiceResponse(Guid Id, string OriginalFileName, InvoiceStatus Status, DateTimeOffset CreatedAt);
