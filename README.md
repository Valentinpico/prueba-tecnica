# Inventory Management System

## Prerequisites

- Docker Desktop
- .NET 9 SDK (only required for local dev without Docker)

## Quick Start

```bash
docker compose up --build
```

- Client: http://localhost:3000
- API: http://localhost:5000
- Swagger: http://localhost:5000/swagger

## Local Dev (without Docker)

1. Run SQL Server locally or adjust the connection string to use a SQLite provider.
2. Update `src/InventoryManagement.Api/appsettings.Development.json` with your connection string.
3. Run the API:
   ```bash
   dotnet run --project src/InventoryManagement.Api
   ```
4. Run the client:
   ```bash
   dotnet run --project src/InventoryManagement.Client
   ```

## Run Migrations

```bash
dotnet ef database update --project src/InventoryManagement.Api
```

Add a new migration:

```bash
dotnet ef migrations add <MigrationName> --project src/InventoryManagement.Api
```

## Default Credentials

| Field    | Value                  |
|----------|------------------------|
| Email    | admin@inventory.local  |
| Password | Admin1234!             |

## Environment Variables

| Variable                              | Description                         | Default                                    |
|---------------------------------------|-------------------------------------|--------------------------------------------|
| `ConnectionStrings__DefaultConnection`| SQL Server connection string        | Points to `db` service on port 1433        |
| `Jwt__Key`                            | JWT signing key (min 32 chars)      | `super-secret-key-change-in-production-32chars` |
| `Jwt__Issuer`                         | JWT issuer                          | `InventoryManagement`                      |
| `Jwt__Audience`                       | JWT audience                        | `InventoryManagement`                      |
| `Jwt__ExpiryMinutes`                  | Token lifetime in minutes           | `480`                                      |
| `LowStock__Threshold`                 | Units below which stock is "low"    | `10`                                       |
| `LowStock__CheckIntervalMinutes`      | How often the monitor runs          | `5`                                        |
| `ASPNETCORE_ENVIRONMENT`              | Runtime environment                 | `Production` (Docker), `Development` (local)|

## Run Tests

```bash
dotnet test tests/InventoryManagement.Tests
```
