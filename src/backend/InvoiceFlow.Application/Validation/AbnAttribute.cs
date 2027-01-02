using System.ComponentModel.DataAnnotations;
using InvoiceFlow.Domain.Validation;

namespace InvoiceFlow.Application.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class AbnAttribute() : ValidationAttribute("The {0} field must be a valid 11-digit ABN.")
{
    public override bool IsValid(object? value) =>
        value is null || value is string text && (string.IsNullOrWhiteSpace(text) || Abn.IsValid(text));
}
