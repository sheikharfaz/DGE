# Backend agent guide (.NET 10)

## Commands (from `backend/`)
- `dotnet build DgeNews.slnx`
- `dotnet test DgeNews.slnx`
- `dotnet run --project src/DgeNews.Api` → http://localhost:5080

## Architecture
`Api → Business → DataAccess`, and everyone may use `Contracts`.
| Project | Owns | Never |
|---|---|---|
| Api | Endpoints, auth wiring, HTTP status mapping | SQL, HttpClient, business rules, referencing DataAccess types |
| Business | Rules, merging, tokens, validation of domain data | SQL, HTTP types |
| DataAccess | Repositories (Dapper), SQLite, external news APIs | Business rules |
| Contracts | DTO records | Any dependency |

`DgeNews.Architecture.Tests` fails the build if a layer is skipped.

## Repository pattern
- One interface per aggregate: `IFavoriteRepository`, `IUserRepository`.
- Dapper only, parameterised SQL only, SQL kept inside the repository.
- Every favourites method takes `username` as a required argument.
- Get connections from `IDbConnectionFactory`; open one per operation and dispose it.
- Remote news APIs are `INewsSource`, not repositories (read-only, remote).

## Conventions
- Minimal APIs, one `Map…Endpoints` extension per feature.
- Errors are ProblemDetails. Upstream failures are data (`failedSources`), not exceptions.
- Async all the way with `CancellationToken`. No `.Result` or `.Wait()`.
- Each layer registers itself: `AddBusiness()` calls `AddDataAccess()`.

## Testing
- xUnit. Test names start with the AC ID.
- `Business.Tests`: pure units with fakes. `Api.Tests`: `WebApplicationFactory` with a temp SQLite file and fake news sources (no network).

## Don't
EF Core, MediatR, AutoMapper, a shared static connection, secrets in `appsettings.json`.
