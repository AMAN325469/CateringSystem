# Security Notes — Rasoi Royale Catering (`CateringSystem`)

## 1. Authentication & Password Storage
- **PBKDF2 Hashing:** Administrator passwords are stored exclusively as ASP.NET Core Identity V3 PBKDF2-HMAC-SHA256 hashes (`PasswordHasher<Admin>`). Plaintext passwords are never stored or logged.
- **Seed Safety:** `DbSeeder.SeedAdminAsync` reads `AdminSeed:Password` from configuration / `dotnet user-secrets`. The application **refuses to start in `Production`** if `AdminSeed:Password` equals the documented local-development password.
- **Cookie Security:** `HttpOnly = true`, `SameSite = Lax`, `SecurePolicy = Always` outside Development, 30-minute sliding expiration.
- **Lockout & Rate Limiting:** `AdminAuthService` enforces a 5-failure 10-minute lockout per username via `IMemoryCache` (single-instance deployment assumption; for multi-node deployments, replace `IMemoryCache` with distributed Redis cache). `LoginPost` is additionally rate-limited per IP (15 req/min).

## 2. CSRF, Over-Posting & XSS Protection
- **Global Anti-Forgery:** `AutoValidateAntiforgeryTokenAttribute` is registered globally on all MVC controllers, validating every state-changing POST request.
- **ViewModel Binding:** Controllers bind only explicit ViewModels (`BookingCreateViewModel`, `MenuItemFormViewModel`, etc.), never EF Core entities.
- **Razor Output Encoding & CSP:** All user-supplied values are HTML-encoded by Razor (`@Html.Raw` is never used on user input). `SecurityHeadersMiddleware` emits `Content-Security-Policy`, `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy`, and `Permissions-Policy`.

## 3. SQL Injection & CSV Formula Injection
- **Parameterized Queries:** All database access uses EF Core LINQ queries; no string-concatenated SQL exists in the codebase.
- **CSV Export Neutralization:** `CsvExportHelper.EscapeCell` prefixes any cell starting with `=`, `+`, `-`, `@`, `\t`, or `\r` with `'` before RFC 4180 quoting.

## 4. Secure File Uploads (`FileUploadService`)
- Allow-listed extensions only: `.jpg`, `.jpeg`, `.png`, `.webp`.
- Verified `Content-Type` header **and** file magic bytes.
- Maximum size enforced at 2 MB (`2,097,152` bytes).
- Files are saved with `Guid.NewGuid()` random names under `wwwroot/uploads/{menu|services}`; previous uploaded files are deleted when replaced or removed.

## 5. Production Database Least Privilege
In production SQL Server deployments, the application's SQL login should **not** be `db_owner`. After running migrations via a deployment pipeline, grant the runtime application login only:
- `db_datareader`
- `db_datawriter`
(plus `EXECUTE` on any required stored procedures if added in the future).
