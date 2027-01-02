using System.ComponentModel.DataAnnotations;
using InvoiceFlow.Application.Validation;

namespace InvoiceFlow.Application.Suppliers;

public record CreateSupplierRequest(
    [Required, StringLength(200)] string Name,
    [Abn] string? Abn,
    [EmailAddress, StringLength(254)] string? Email);
