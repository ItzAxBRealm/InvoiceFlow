using InvoiceFlow.Application.Suppliers;

namespace InvoiceFlow.Api.Endpoints;

public static class SupplierEndpoints
{
    public static void MapSupplierEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/companies/{companyId:guid}/suppliers");

        group.MapGet("/", async (Guid companyId, SupplierService service, CancellationToken cancellationToken) =>
            await service.ListAsync(companyId, cancellationToken) is { } suppliers
                ? Results.Ok(suppliers)
                : Results.NotFound());

        group.MapPost("/", async (Guid companyId, CreateSupplierRequest request, SupplierService service, CancellationToken cancellationToken) =>
        {
            try
            {
                return await service.CreateAsync(companyId, request, cancellationToken) is { } supplier
                    ? Results.Json(supplier, statusCode: StatusCodes.Status201Created)
                    : Results.NotFound();
            }
            catch (DuplicateSupplierAbnException exception)
            {
                return Results.Problem(exception.Message, statusCode: StatusCodes.Status409Conflict);
            }
        });
    }
}
