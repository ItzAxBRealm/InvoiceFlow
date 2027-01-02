using InvoiceFlow.Application.Invoices;

namespace InvoiceFlow.Api.Endpoints;

public static class InvoiceEndpoints
{
    public static void MapInvoiceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/companies/{companyId:guid}/invoices");

        group.MapGet("/", async (Guid companyId, InvoiceService service, CancellationToken cancellationToken) =>
            await service.ListAsync(companyId, cancellationToken) is { } invoices
                ? Results.Ok(invoices)
                : Results.NotFound());

        group.MapPost("/", async (Guid companyId, IFormFile file, InvoiceService service, CancellationToken cancellationToken) =>
        {
            try
            {
                await using var content = file.OpenReadStream();
                return await service.UploadAsync(companyId, file.FileName, content, cancellationToken) is { } invoice
                    ? Results.Json(invoice, statusCode: StatusCodes.Status201Created)
                    : Results.NotFound();
            }
            catch (InvalidInvoiceFileException exception)
            {
                return Results.ValidationProblem(new Dictionary<string, string[]> { ["file"] = [exception.Message] });
            }
        }).DisableAntiforgery();
    }
}
