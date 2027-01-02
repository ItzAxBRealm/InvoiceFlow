# InvoiceFlow

Run all commands from the repository root. Development and tests use SQL Server LocalDB (`(localdb)\MSSQLLocalDB`).

- First-time setup: `dotnet tool restore`
- Build: `dotnet build InvoiceFlow.slnx`
- Test: `dotnet test --solution InvoiceFlow.slnx` (creates and deletes its own temporary database)
- Start local file storage, needed for invoice uploads but not tests: `npx azurite@3.38.0 --silent --skipApiVersionCheck --location .azurite`
- Run the API: `dotnet run --project src/backend/InvoiceFlow.Api --launch-profile http`
- Add a migration: `dotnet ef migrations add <Name> --project src/backend/InvoiceFlow.Infrastructure --startup-project src/backend/InvoiceFlow.Api --output-dir Persistence/Migrations`
- Apply migrations: `dotnet ef database update --project src/backend/InvoiceFlow.Infrastructure --startup-project src/backend/InvoiceFlow.Api`

EF Core omits a foreign key index when a filtered index starts with the same column. Declare the plain index explicitly with `HasIndex`.
