using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using InvoiceFlow.Application.Companies;
using InvoiceFlow.Application.Invoices;
using InvoiceFlow.Domain.Entities;
using InvoiceFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace InvoiceFlow.Tests;

public class InvoiceEndpointTests(ApiFactory factory)
{
    private const int TenMegabytes = 10 * 1024 * 1024;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };
    private readonly HttpClient _client = factory.CreateClient();

    private static CancellationToken Token => TestContext.Current.CancellationToken;
    private static string Url(Guid companyId) => $"/api/companies/{companyId}/invoices";

    private static byte[] Pdf(int size = 100)
    {
        var bytes = new byte[size];
        "%PDF-1.7"u8.CopyTo(bytes);
        return bytes;
    }

    private async Task<HttpResponseMessage> UploadAsync(Guid companyId, byte[] content, string fileName = "invoice.pdf")
    {
        using var form = new MultipartFormDataContent { { new ByteArrayContent(content), "file", fileName } };
        return await _client.PostAsync(Url(companyId), form, Token);
    }

    private Task<List<InvoiceResponse>?> ListAsync(Guid companyId) =>
        _client.GetFromJsonAsync<List<InvoiceResponse>>(Url(companyId), JsonOptions, Token);

    private IEnumerable<string> StoredPaths(Guid companyId) =>
        factory.FileStorage.Files.Keys.Where(path => path.StartsWith($"{companyId}/"));

    [Fact]
    public async Task Upload_stores_the_file_and_creates_an_uploaded_invoice()
    {
        var companyId = await factory.CreateCompanyAsync();
        var pdf = Pdf();

        var response = await UploadAsync(companyId, pdf);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Contains("\"status\":\"Uploaded\"", await response.Content.ReadAsStringAsync(Token));
        await using var db = factory.CreateDbContext();
        var invoice = await db.Invoices.SingleAsync(i => i.CompanyId == companyId, Token);
        Assert.Equal(("invoice.pdf", InvoiceStatus.Uploaded), (invoice.OriginalFileName, invoice.Status));
        Assert.Equal(pdf, factory.FileStorage.Files[invoice.BlobStoragePath]);
    }

    [Theory]
    [InlineData("../../secret.pdf")]
    [InlineData(@"C:\invoices\secret.pdf")]
    public async Task Upload_never_uses_the_supplied_path(string fileName)
    {
        var companyId = await factory.CreateCompanyAsync();

        await UploadAsync(companyId, Pdf(), fileName);

        Assert.Equal("secret.pdf", Assert.Single((await ListAsync(companyId))!).OriginalFileName);
        Assert.DoesNotContain("secret", Assert.Single(StoredPaths(companyId)));
    }

    public static TheoryData<byte[], string> InvalidFiles => new()
    {
        { [], "empty.pdf" },
        { "%PD"u8.ToArray(), "short.pdf" },
        { "MZ not a pdf"u8.ToArray(), "renamed.pdf" },
        { Pdf(TenMegabytes + 1), "large.pdf" },
        { Pdf(), new string('x', 257) + ".pdf" }
    };

    [Theory]
    [MemberData(nameof(InvalidFiles), DisableDiscoveryEnumeration = true)]
    public async Task Upload_rejects_invalid_files(byte[] content, string fileName)
    {
        var companyId = await factory.CreateCompanyAsync();

        var response = await UploadAsync(companyId, content, fileName);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty((await ListAsync(companyId))!);
        Assert.Empty(StoredPaths(companyId));
    }

    [Fact]
    public async Task Upload_accepts_a_file_of_exactly_ten_megabytes()
    {
        var response = await UploadAsync(await factory.CreateCompanyAsync(), Pdf(TenMegabytes));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Upload_without_a_file_is_rejected()
    {
        using var form = new MultipartFormDataContent { { new StringContent("value"), "other" } };

        var response = await _client.PostAsync(Url(await factory.CreateCompanyAsync()), form, Token);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task List_returns_only_that_companys_invoices_newest_first()
    {
        var companyId = await factory.CreateCompanyAsync();
        await UploadAsync(companyId, Pdf(), "first.pdf");
        await UploadAsync(companyId, Pdf(), "second.pdf");
        await UploadAsync(await factory.CreateCompanyAsync(), Pdf(), "other.pdf");

        var invoices = await ListAsync(companyId);

        Assert.Equal(["second.pdf", "first.pdf"], invoices!.Select(i => i.OriginalFileName));
    }

    [Fact]
    public async Task Unknown_company_returns_not_found_and_stores_nothing()
    {
        var unknown = Guid.NewGuid();

        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync(Url(unknown), Token)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await UploadAsync(unknown, Pdf())).StatusCode);
        Assert.Empty(StoredPaths(unknown));
    }

    [Fact]
    public async Task Stored_file_is_removed_when_the_database_save_fails()
    {
        var storage = new InMemoryInvoiceFileStorage();
        var service = new InvoiceService(new ExistingCompany(), new FailingInvoiceRepository(storage), storage);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.UploadAsync(Guid.NewGuid(), "invoice.pdf", new MemoryStream(Pdf()), Token));

        Assert.Empty(storage.Files);
    }

    private class ExistingCompany : ICompanyRepository
    {
        public Task<bool> ExistsAsync(Guid companyId, CancellationToken cancellationToken) => Task.FromResult(true);
    }

    private class FailingInvoiceRepository(InMemoryInvoiceFileStorage storage) : IInvoiceRepository
    {
        public Task<List<Invoice>> ListAsync(Guid companyId, CancellationToken cancellationToken) => throw new NotSupportedException();

        public Task AddAsync(Invoice invoice, CancellationToken cancellationToken)
        {
            Assert.Single(storage.Files);
            throw new InvalidOperationException("Database unavailable");
        }
    }
}
