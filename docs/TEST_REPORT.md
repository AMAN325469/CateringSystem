# Test Report — Rasoi Royale Catering (`CateringSystem`)

**Date:** 2026-12-19  
**Target Framework:** .NET 8.0 (`net8.0`)  
**Environment:** Windows (non-admin shell; no SQL Server / LocalDB / Docker installed on host)

---

## 1. Build & Static Analysis

| Check | Command | Outcome | Notes |
|---|---|---|---|
| Strict Build (`-warnaserror`) | `dotnet build CateringSystem.sln -warnaserror --nologo` | **PASS** | 0 Warning(s), 0 Error(s) |
| Formatting Check | `dotnet format CateringSystem.sln --verify-no-changes` | **PASS** | Matches `.editorconfig` |
| EF Core Migration & SQL Script | `dotnet ef migrations add InitialCreate` / `dotnet ef migrations script --idempotent` | **PASS** | Generated `InitialCreate` and `database/CateringDB.sql` |

---

## 2. Unit Tests (`Category!=Integration`)

Executed via:
```powershell
dotnet test CateringSystem.sln --filter "Category!=Integration" --nologo
```

| Test Class | Tests | Passed | Failed | Skipped | Coverage |
|---|---:|---:|---:|---:|---|
| `BookingStatusRulesTests` | 15 | 15 | 0 | 0 | All allowed (`Pending→Confirmed/Rejected`, `Confirmed→Completed/Rejected`) and forbidden transitions |
| `BookingReferenceGeneratorTests` | 2 | 2 | 0 | 0 | `BMC-yyyyMMdd-NNNN` format and cryptographic uniqueness |
| `CsvExportHelperTests` | 8 | 8 | 0 | 0 | Formula injection prefixing (`=`, `+`, `-`, `@`, `\t`), quote escaping, UTF-8 BOM |
| `ValidatorTests` | 8 | 8 | 0 | 0 | Phone 10-digit regex, guest range `10..5000`, `FutureOrTodayDateAttribute`, `PackageFormViewModel` min/max |
| `FileUploadAndPasswordTests` | 3 | 3 | 0 | 0 | Magic bytes (PNG/JPG/EXE), 2 MB limit, extension allow-list, PBKDF2 `PasswordHasher<Admin>` round-trip |
| **Total Unit Tests** | **36** | **36** | **0** | **0** | **100% Pass** |

---

## 3. SQL Server Integration Tests (`Category=Integration`)

Implemented in `tests/CateringSystem.Tests/SqlServerIntegrationTests.cs` (6 test methods / 7 test cases) targeting `CateringDB_Test` via `SqlServerTestFixture`:
- `CreateBooking_NewAndReturningCustomer_PersistsAndReusesCustomer`
- `DeleteCategoryWithItems_AndPackageWithBookings_AreBlocked`
- `UpdateStatus_StaleRowVersion_ReturnsConcurrencyConflict`
- `CheckConstraint_GuestsOutOfBounds_ThrowsDbUpdateException` (`9` and `5001`)
- `SearchFilterPaging_AndDashboardCounts_WorkAgainstSqlServer`

**Status:** **NOT RUN** on this host because Microsoft SQL Server / LocalDB / Docker is not installed and cannot be installed without Windows Administrator privileges.

### Exact Reproduction Steps (on any machine with SQL Server LocalDB or SQL Server Express)
1. Ensure SQL Server LocalDB is running (`sqllocaldb start MSSQLLocalDB`) or set `CATERING_TEST_CONNECTION` to a SQL Server instance.
2. Run:
   ```powershell
   dotnet test CateringSystem.sln
   ```

---

## 4. End-to-End (E2E) Browser & Persistence Checks

**Status:** **NOT RUN** on this host because `Program.cs` connects to Microsoft SQL Server (`CateringDB`) on startup for EF Core migrations and catalog/booking queries, and no SQL Server instance is available on this non-admin host.

### Exact Reproduction Steps
1. Run `.\scripts\setup.ps1` (with SQL Server LocalDB or SQL Server Express available).
2. Run `dotnet run --project src/CateringSystem/CateringSystem.csproj`.
3. Follow `docs/DEMO_SCRIPT.md` to verify all public pages, booking submission, tracking, admin login/lockout, CRUD operations, CSV export, and data persistence across app restarts.
