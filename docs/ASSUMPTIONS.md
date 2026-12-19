# Assumptions & Environment Log

## Environment Pre-flight
- **OS**: Windows
- **Workspace**: `c:\Users\priyanshu dubey\OneDrive\Desktop\PROJECTS\aman proj`
- **Reference folder**: Not present in workspace (`reference/479.docx`, `CateringDB_Package.zip`, and 14-diagram package were not provided). All artifacts are built directly from the Master Prompt specification.
- **Java**: OpenJDK 25.0.4.1 LTS (available for PlantUML).
- **.NET SDK**: Installed `.NET 8.0.428` (`net8.0`) to `%USERPROFILE%\.dotnet` and `dotnet-ef 8.0.34` to `%USERPROFILE%\.dotnet\tools`.
- **SQL Server**: Not installed on this machine (`sqllocaldb` not found, no SQL Server Windows service, no Docker, and shell is non-elevated `IsAdmin: False` so MSI/EXE installers requiring UAC cannot run). Application uses `UseSqlServer` (`CateringDB`) exclusively; SQL Server-dependent integration/E2E DB tests will be marked **NOT RUN** with exact reproduction steps unless SQL Server becomes available.
- **Graphviz & PlantUML**: Portable Graphviz and `plantuml.jar` will be placed in `tools/` (excluded from git) for rendering the 14 diagrams in Phase 8.

## Architectural & Design Assumptions
1. **Target Framework**: `net8.0` (LTS) with nullable reference types and `ImplicitUsings` enabled.
2. **Vendored Frontend Assets**: Bootstrap 5, Bootstrap Icons, Chart.js, and local font CSS/files (or system/local font fallbacks if offline) are stored in `wwwroot/lib/` with zero runtime CDN dependency.
3. **Authentication & Lockout**: Cookie-based authentication for Admin (`CookieAuthenticationDefaults.AuthenticationScheme`) with `PasswordHasher<Admin>` (ASP.NET Core Identity V3 PBKDF2). Login rate-limiting / 5-failure 10-minute lockout is implemented using `IMemoryCache` (single-instance deployment assumption, documented in `SECURITY_NOTES.md`).
4. **Honeypot & Public POST Rate Limiting**: ASP.NET Core built-in `AddRateLimiter` (per-IP fixed window) + hidden honeypot field on `/Booking/Create` and `/Contact`.
5. **Photography**: Real royalty-free or locally generated SVG/WebP food illustrations/photos stored under `wwwroot/images/` with `CREDITS.md` documenting sources/licensing.
6. **CSV Export Formula Injection Protection**: Any cell starting with `=`, `+`, `-`, `@`, `\t`, or `\r` is prefixed with a single quote `'` before RFC 4180 quoting.
