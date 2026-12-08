# Hospital Management System

A server-rendered ASP.NET Core MVC application for managing hospital locations, rooms, contacts, and user accounts. The solution uses ASP.NET Core Identity for authentication and SQL Server for persistence.

## Requirements

- .NET 6 SDK
- SQL Server or SQL Server LocalDB

> **Support status:** .NET 6 is out of support. Upgrade the target framework and matching ASP.NET Core/Entity Framework packages to a currently supported LTS release before deploying this application.

## Run locally

1. Configure the `DefaultConnection` connection string in `Hospital.Web/appsettings.json`, or override it with the `ConnectionStrings__DefaultConnection` environment variable.
2. From the repository root, run:

   ```sh
   dotnet run --project Hospital.Web
   ```

The application applies pending Entity Framework migrations on startup. For a fresh database, configure an administrator before the first run:

```powershell
$env:InitialAdmin__Email = "admin@example.com"
$env:InitialAdmin__Password = "<a strong, unique password>"
dotnet run --project Hospital.Web
```

The administrator is created only when both settings are present. No default administrator password is shipped. Keep credentials in environment variables or a secret store, never in committed configuration files. The application ensures its Identity roles exist on startup.

Identity email flows (such as password resets) require an SMTP server. Configure `Email__From`, `Email__Smtp__Host`, `Email__Smtp__Port`, and `Email__Smtp__EnableSsl`; add `Email__Smtp__Username` and `Email__Smtp__Password` when the server requires authentication. Email delivery reports an error instead of silently claiming success when these settings are missing or invalid.

## Solution structure

- `Hospital.Web` — MVC application, Identity pages, and static assets
- `Hospital.Services` — application services
- `Hospital.Repositories` — Entity Framework Core context and repository implementations
- `Hospital.Modals` — domain entities
- `Hospital.ViewModels` — MVC view models and pagination
- `Hospital.Utilities` — startup initialization and shared utilities

## Database migrations

Create a migration from the repository root with:

```sh
dotnet ef migrations add <MigrationName> --project Hospital.Repositories --startup-project Hospital.Web
```

Review generated migrations before applying them. The application applies pending migrations automatically at startup.
