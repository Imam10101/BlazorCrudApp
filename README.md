# Blazor CRUD App

Client management (create, list, edit, delete) with a **Blazor WebAssembly** front end and an **ASP.NET Core Web API** back end, both on **.NET 8**.

| Project | Responsibility |
|---|---|
| `BlazorCrudApp` | Web API: `ClientsController`, EF Core 8 `DbContext`, SQL Server |
| `BlazorApplication` | Blazor WebAssembly app: client pages (Index, Create, Edit, Delete) calling the API with `HttpClient` |

## Run it

1. Set your SQL Server connection string in `BlazorCrudApp/appsettings.json`.
2. Create the database from the included migration (Package Manager Console, default project: `BlazorCrudApp`):
   ```
   Update-Database
   ```
3. Start `BlazorCrudApp` (the API), then start `BlazorApplication`. The client pages call the API at `https://localhost:1010`.

## Tech

C# · .NET 8 · Blazor WebAssembly · ASP.NET Core Web API · EF Core 8 · SQL Server
