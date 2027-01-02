using InvoiceFlow.Domain.Entities;
using InvoiceFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace InvoiceFlow.Tests;

public class InvoicePersistenceTests(ApiFactory factory)
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    private async Task<Supplier> CreateSupplierAsync()
    {
        var supplier = new Supplier { CompanyId = await factory.CreateCompanyAsync(), Name = "Supplier" };
        await SaveAsync(supplier);
        return supplier;
    }

    private static Invoice NewInvoice(Supplier supplier, string? number, InvoiceStatus status = InvoiceStatus.Uploaded) => new()
    {
        CompanyId = supplier.CompanyId,
        SupplierId = supplier.Id,
        InvoiceNumber = number,
        Status = status,
        OriginalFileName = "invoice.pdf",
        BlobStoragePath = "invoices/invoice.pdf"
    };

    private async Task SaveAsync(object entity)
    {
        await using var db = factory.CreateDbContext();
        db.Add(entity);
        await db.SaveChangesAsync(Token);
    }

    [Fact]
    public async Task Duplicate_invoice_number_from_the_same_supplier_is_blocked()
    {
        var supplier = await CreateSupplierAsync();
        await SaveAsync(NewInvoice(supplier, "INV-1"));

        await Assert.ThrowsAsync<DbUpdateException>(() => SaveAsync(NewInvoice(supplier, "INV-1")));
    }

    [Fact]
    public async Task Invoice_number_can_be_reused_after_rejection()
    {
        var supplier = await CreateSupplierAsync();
        await SaveAsync(NewInvoice(supplier, "INV-1", InvoiceStatus.Rejected));

        await SaveAsync(NewInvoice(supplier, "INV-1"));
    }

    [Fact]
    public async Task Invoices_without_a_number_can_coexist()
    {
        var supplier = await CreateSupplierAsync();

        await SaveAsync(NewInvoice(supplier, null));
        await SaveAsync(NewInvoice(supplier, null));
    }

    [Fact]
    public async Task Saving_over_a_newer_change_is_blocked()
    {
        var invoice = NewInvoice(await CreateSupplierAsync(), "INV-1");
        await SaveAsync(invoice);
        await using var firstManager = factory.CreateDbContext();
        await using var secondManager = factory.CreateDbContext();
        var firstCopy = await firstManager.Invoices.SingleAsync(i => i.Id == invoice.Id, Token);
        var secondCopy = await secondManager.Invoices.SingleAsync(i => i.Id == invoice.Id, Token);

        firstCopy.Status = InvoiceStatus.Rejected;
        await firstManager.SaveChangesAsync(Token);
        secondCopy.Status = InvoiceStatus.Approved;

        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => secondManager.SaveChangesAsync(Token));
    }

    [Fact]
    public async Task Quantity_and_unit_price_keep_four_decimal_places()
    {
        var invoice = NewInvoice(await CreateSupplierAsync(), "INV-1");
        invoice.Items.Add(new InvoiceItem { Description = "Hours", Quantity = 0.125m, UnitPrice = 0.0125m });
        await SaveAsync(invoice);

        await using var db = factory.CreateDbContext();
        var item = await db.InvoiceItems.SingleAsync(i => i.InvoiceId == invoice.Id, Token);

        Assert.Equal((0.125m, 0.0125m), (item.Quantity, item.UnitPrice));
    }
}
