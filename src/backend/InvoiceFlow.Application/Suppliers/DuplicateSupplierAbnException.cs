namespace InvoiceFlow.Application.Suppliers;

public class DuplicateSupplierAbnException(Exception innerException)
    : Exception("A supplier with this ABN already exists.", innerException);
