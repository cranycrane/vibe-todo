# VibeToDo

VibeToDo is a small dark-theme TODO/task manager for programmers and vibe coders. It is built as a minimal CRUD web application for deployment to Microsoft Azure PaaS services.

## Tech stack

- ASP.NET Core Razor Pages
- .NET 10
- Entity Framework Core
- ASP.NET Core Identity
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

Open one of the local URLs:

```text
https://localhost:7207
http://localhost:5207
```

`dotnet run` also prints the active URL in the terminal as `Now listening on: ...`.

The included `Properties/launchSettings.json` runs the app in `Development` mode for local `dotnet run`, so user secrets are loaded automatically.

## Authentication

The app requires login before the dashboard and TODO features can be used. Registration is enabled from the login page.

A default demo user is seeded from configuration:

```text
Email: demo@vibetodo.local
Password: VibeToDo!2026
```

The seed values live in `appsettings.json`:

```json
{
  "SeedUser": {
    "Email": "demo@vibetodo.local",
    "Password": "VibeToDo!2026"
  }
}
```

For a real deployment, override these values in Azure App Service configuration or remove the seed user after testing.

To run only migrations and default-user seeding without starting the web server:

```bash
dotnet run -- --seed-only
```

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

For Azure App Service, configure this as an application setting or connection string named `DefaultConnection`. If using application settings, the exact key must be:

```text
ConnectionStrings__DefaultConnection
```

Do not use only `DefaultConnection` as a plain application setting; the app reads `ConnectionStrings:DefaultConnection`.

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

Manual ZIP deployment example:

```bash
dotnet publish VibeToDo.csproj -c Release -o publish
cd publish
zip -r ../vibetodo.zip .
cd ..
az webapp deploy \
  --resource-group pa200-hw2-vibetodo \
  --name app-vibetodo-jakub-pa053 \
  --src-path vibetodo.zip \
  --type zip
```
