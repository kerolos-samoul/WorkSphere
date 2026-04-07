# Demo MVC G03 Solution

## Project Links

- Repository: `https://github.com/kerolos-samoul/WorkSphere`
- Server (Production): `http://work-sphere.runasp.net/`
- Sign Up Page (for testing): `http://work-sphere.runasp.net/Account/SignUp`

ASP.NET Core MVC application targeting `.NET 5` with layered architecture:

- `Demo.PL`: Presentation layer (MVC)
- `Demo.BLL`: Business logic layer (repositories + unit of work)
- `Demo.DAL`: Data access layer (EF Core + Identity)

## Tech Stack

- ASP.NET Core MVC (`net5.0`)
- Entity Framework Core 5 (SQL Server)
- ASP.NET Core Identity
- AutoMapper
- MailKit
- Twilio

## Prerequisites

- .NET 5 SDK
- SQL Server (or accessible SQL Server instance)
- EF Core CLI tools

Install EF tool if needed:

```bash
dotnet tool install --global dotnet-ef
```

## Configure Application

Update connection string in `Demo.PL/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "<your-sql-server-connection-string>"
}
```

> Recommended: do not keep secrets in source control. Move API keys/passwords to User Secrets or environment variables.

## Database Setup (Important)

This project uses EF Core migrations (existing migrations are in `Demo.DAL/Data/Migrations`).

Run:

```bash
dotnet ef database update --project Demo.DAL --startup-project Demo.PL
```

If you see error like `Invalid object name 'Departments'`, it usually means migrations were not applied to the current database.

## Run the App

```bash
dotnet run --project Demo.PL
```

Then open the URL shown in terminal.

Run on a specific local URL:

```bash
dotnet run --project Demo.PL --urls "https://localhost:5001;http://localhost:5000"
```

## Common Commands

Create a new migration:

```bash
dotnet ef migrations add <MigrationName> --project Demo.DAL --startup-project Demo.PL
```

Apply migrations:

```bash
dotnet ef database update --project Demo.DAL --startup-project Demo.PL
```
