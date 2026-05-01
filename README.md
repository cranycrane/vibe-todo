# VibeToDo

VibeToDo is a small dark-theme TODO/task manager for programmers and vibe coders. It is built as a minimal CRUD web application for deployment to Microsoft Azure PaaS services.

## Tech stack

- ASP.NET Core Razor Pages
- .NET 10
- Entity Framework Core
- SQL Server / Azure SQL Database
- Static assets in `wwwroot`, with optional external asset base URL support

## Run locally

Install the .NET 10 SDK and make sure you have access to a SQL Server instance.

```bash
dotnet restore
dotnet tool install --global dotnet-ef
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=VibeToDo;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True;MultipleActiveResultSets=true"
dotnet ef database update
dotnet run
```

Open the URL shown by `dotnet run`.

## Database configuration

The application reads its database connection from:

```text
ConnectionStrings:DefaultConnection
```

Do not store production credentials in source control. For local development, use user secrets. For Azure App Service, configure the connection string in the App Service configuration settings.

Example Azure-style environment variable name:

```text
ConnectionStrings__DefaultConnection
```

## EF Core migrations

An initial migration is included in `Migrations/`.

Useful commands:

```bash
dotnet ef migrations add MigrationName
dotnet ef database update
dotnet ef migrations list
```

In development mode, pending migrations are applied automatically at startup. In production, apply migrations manually or through your deployment pipeline before starting the app.

## Static assets and Azure Blob Storage

Static files currently live in:

- `wwwroot/css/site.css`
- `wwwroot/js/site.js`
- `wwwroot/images/logo.svg`

The app supports this configuration section:

```json
{
  "StaticAssets": {
    "BaseUrl": ""
  }
}
```

When `StaticAssets:BaseUrl` is empty, assets load from local `wwwroot`.

When it is set, the layout builds asset URLs from that external base URL. For example:

```json
{
  "StaticAssets": {
    "BaseUrl": "https://yourstorage.blob.core.windows.net/assets"
  }
}
```

Then `/css/site.css` is loaded as:

```text
https://yourstorage.blob.core.windows.net/assets/css/site.css
```

## Azure deployment notes

- Create an Azure SQL Database and copy its connection string.
- Create an Azure App Service for the ASP.NET Core app.
- Set `ConnectionStrings:DefaultConnection` in App Service configuration.
- Optionally upload `wwwroot/css`, `wwwroot/js`, and `wwwroot/images` to Azure Blob Storage and set `StaticAssets:BaseUrl`.
- Use GitHub Actions to restore, build, publish, and deploy the app to Azure App Service.
