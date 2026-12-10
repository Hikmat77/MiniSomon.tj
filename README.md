# MiniSomon.tj

## Authentication and authorization

- Register with `POST /auth/register` and log in with `POST /auth/login`.
- The first registered account is an `Admin` if the database has no Admin; later registrations get the `User` role.
- Resource endpoints require a JWT. Ads and categories can be read by authenticated users; creating an ad assigns it to the caller.
- Ads, categories, users, and favorites use paginated list responses; ads and categories also support text search.
- Users can update or delete only their own ads and favorites. Admins can manage all ads and users.
- Category create, update and delete operations, plus listing all users, are Admin-only.
- `POST /auth/logout` is stateless; the client must discard its JWT.
- User passwords are stored using ASP.NET Core's password hasher. Existing SHA-256 password hashes are upgraded after a successful login.

Set a local JWT key with user secrets before running the API:

```powershell
dotnet user-secrets set "Jwt:Key" "<at-least-32-random-bytes>" --project WebApi
```

The issuer, audience and token lifetime are configured in `WebApi/appsettings.json`. Do not commit the signing key.

## Database migrations

The API applies pending EF Core migrations at startup. The authentication migration adds a `role` column and a unique email index; it does not add `IsActive` or deactivation behavior.

For EF CLI operations, provide the database connection through the `ConnectionStrings__DefaultConnection` environment variable:

```powershell
$env:ConnectionStrings__DefaultConnection = "<your-connection-string>"
dotnet ef database update --project Infrastructure --startup-project WebApi --context AppDbContext
```
