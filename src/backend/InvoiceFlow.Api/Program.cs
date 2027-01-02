using InvoiceFlow.Api.Endpoints;
using InvoiceFlow.Application.Suppliers;
using InvoiceFlow.Infrastructure;
using InvoiceFlow.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddScoped<SupplierService>();
builder.Services.AddValidation();

var app = builder.Build();

if (app.Environment.IsDevelopment())
    await app.Services.SeedDevelopmentDataAsync();

app.MapGet("/", () => "Welcome to InvoiceFlow API");
app.MapGet("/api/health", () => "InvoiceFlow is running successfully");

app.MapGet("/api/info", () =>
{
    return new
    {
        Name = "InvoiceFlow",
        Version = "1.0.0",
        Status = "Development",
        Currency = "AUD"
    };
});

app.MapSupplierEndpoints();

app.Run();