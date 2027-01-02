namespace InvoiceFlow.Application.Invoices;

public class InvalidInvoiceFileException(string message) : Exception(message);
