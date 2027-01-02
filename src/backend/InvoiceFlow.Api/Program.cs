using InvoiceFlow.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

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

app.Run();