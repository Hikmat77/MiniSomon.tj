# MiniSomon.tj

## Authentication and authorization

- Register with `POST /api/auth/register` and log in with `POST /api/auth/login`.
- The first registered account is an `Admin` if the database has no Admin; later registrations get the `User` role.
- Ads and categories can be browsed without a token. Creating an ad requires authentication and assigns it to the caller.
- Users can update or delete only their own ads and favorites. Admins can manage all ads and users.
- Category create, update and delete operations, plus listing all users, are Admin-only.
- User passwords are stored using ASP.NET Core's password hasher. Existing SHA-256 password hashes are upgraded after a successful login.

Set a local JWT key with user secrets before running the API:

```powershell
dotnet user-secrets set "Jwt:Key" "<at-least-32-random-bytes>" --project WebApi
```

The issuer, audience and token lifetime are configured in `WebApi/appsettings.json`. Do not commit the signing key.

## Database migrations

The API applies pending EF Core migrations at startup. The authentication migration adds a `role` column and a unique email index; it does not add `IsActive` or deactivation behavior.

For EF CLI operations, provide the database connection through the `ConnectionStrings__DefaultConnection` environment variable. The design-time context factory uses that value and does not start the API or apply migrations:

```powershell
$env:ConnectionStrings__DefaultConnection = "<your-connection-string>"
dotnet ef database update --project Infrastructure --startup-project WebApi --context AppDbContext
```
