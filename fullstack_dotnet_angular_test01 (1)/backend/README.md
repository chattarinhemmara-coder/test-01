# Backend (.NET 8 Web API)

## Run (dev)
```bash
dotnet restore
dotnet run --project Api/Api.csproj
```
- Swagger UI: http://localhost:5146/swagger (port may vary, see console)
- CORS: allow http://localhost:4200
- DB: SQLite file `app.db` auto-created via `EnsureCreated()`