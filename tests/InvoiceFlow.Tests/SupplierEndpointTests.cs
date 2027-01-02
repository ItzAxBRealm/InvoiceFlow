using System.Net;
using System.Net.Http.Json;
using InvoiceFlow.Application.Suppliers;

namespace InvoiceFlow.Tests;

public class SupplierEndpointTests(ApiFactory factory)
{
    private const string ValidAbn = "51824753556";
    private readonly HttpClient _client = factory.CreateClient();

    private static CancellationToken Token => TestContext.Current.CancellationToken;
    private static string Url(Guid companyId) => $"/api/companies/{companyId}/suppliers";

    private Task<HttpResponseMessage> PostAsync(Guid companyId, string? name, string? abn = null, string? email = null) =>
        _client.PostAsJsonAsync(Url(companyId), new { name, abn, email }, Token);

    private Task<List<SupplierResponse>?> ListAsync(Guid companyId) =>
        _client.GetFromJsonAsync<List<SupplierResponse>>(Url(companyId), Token);

    [Fact]
    public async Task Create_normalises_and_saves_the_supplier()
    {
        var companyId = await factory.CreateCompanyAsync();

        var response = await PostAsync(companyId, " Zed Supplies ", "51 824 753 556", "a@example.com");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var saved = Assert.Single((await ListAsync(companyId))!);
        Assert.Equal(("Zed Supplies", ValidAbn, "a@example.com"), (saved.Name, saved.Abn, saved.Email));
    }

    [Theory]
    [InlineData(null, null, null)]
    [InlineData("  ", null, null)]
    [InlineData("Supplier", "51824753557", null)]
    [InlineData("Supplier", null, "not-an-email")]
    public async Task Create_rejects_invalid_input(string? name, string? abn, string? email)
    {
        var companyId = await factory.CreateCompanyAsync();

        var response = await PostAsync(companyId, name, abn, email);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Empty((await ListAsync(companyId))!);
    }

    [Fact]
    public async Task Create_rejects_a_name_over_200_characters()
    {
        var companyId = await factory.CreateCompanyAsync();

        var response = await PostAsync(companyId, new string('x', 201));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_rejects_a_duplicate_abn_in_the_same_company()
    {
        var companyId = await factory.CreateCompanyAsync();
        await PostAsync(companyId, "First", ValidAbn);

        var response = await PostAsync(companyId, "Second", "51 824 753 556");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("First", Assert.Single((await ListAsync(companyId))!).Name);
    }

    [Fact]
    public async Task Create_allows_only_one_of_several_simultaneous_duplicates()
    {
        var companyId = await factory.CreateCompanyAsync();

        var responses = await Task.WhenAll(Enumerable.Range(0, 5).Select(i => PostAsync(companyId, $"Supplier {i}", ValidAbn)));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Created);
        Assert.Equal(4, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));
    }

    [Fact]
    public async Task Create_allows_the_same_abn_in_different_companies()
    {
        var first = await PostAsync(await factory.CreateCompanyAsync(), "Shared", ValidAbn);
        var second = await PostAsync(await factory.CreateCompanyAsync(), "Shared", ValidAbn);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
    }

    [Fact]
    public async Task Create_allows_many_suppliers_without_an_abn()
    {
        var companyId = await factory.CreateCompanyAsync();

        var first = await PostAsync(companyId, "Bob");
        var second = await PostAsync(companyId, "Carol", "");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
    }

    [Fact]
    public async Task List_returns_only_that_companys_suppliers_sorted_by_name()
    {
        var companyId = await factory.CreateCompanyAsync();
        await PostAsync(companyId, "Zed");
        await PostAsync(companyId, "Alpha");
        await PostAsync(await factory.CreateCompanyAsync(), "Other company");

        var suppliers = await ListAsync(companyId);

        Assert.Equal(["Alpha", "Zed"], suppliers!.Select(s => s.Name));
    }

    [Fact]
    public async Task Unknown_company_returns_not_found()
    {
        var unknown = Guid.NewGuid();

        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync(Url(unknown), Token)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await PostAsync(unknown, "Supplier")).StatusCode);
    }
}
