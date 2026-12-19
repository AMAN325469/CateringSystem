# Rasoi Royale Catering — Catering Management and Online Booking System

**Academic Project:** MCA Mini Project (**BMC-353**)  
**University:** Dr. A.P.J. Abdul Kalam Technical University (AKTU)  
**College:** Integrated Academy of Management and Technology, Ghaziabad  

---

## 1. Feature Table (Synopsis vs Enhancement)

| Feature / Module | Classification | Route / Location |
|---|---|---|
| Public Home, About, Services, Menu, Packages, Gallery | Synopsis | `/`, `/Home/*` |
| Online Event Booking (Customer + Pending Booking) | Synopsis | `/Booking/Create`, `/Booking/Confirmation` |
| Contact Inquiry Form (`ContactMessage`) | Synopsis | `/Contact` |
| Admin Authentication (Login, Logout, Lockout) | Synopsis | `/Account/Login`, `/Account/Logout` |
| Admin Dashboard (KPIs, Recent 6 Bookings) | Synopsis | `/Admin` |
| Booking Management & Guarded Status Workflow | Synopsis | `/Admin/Bookings` |
| Menu Item, Category, Package & Service CRUD | Synopsis | `/Admin/MenuItems`, `Categories`, `Packages`, `Services` |
| Customer Directory & Complete Booking History | Synopsis | `/Admin/Customers` |
| Contact Message Inbox (Read/Unread/Delete) | Synopsis | `/Admin/Messages` |
| Track Booking by Reference + Email | **Enhancement** | `/Booking/Track` |
| Live Non-Binding Estimated Amount & Guest Advisory | **Enhancement** | `/Booking/Create` |
| Dashboard Chart.js Breakdown & Upcoming 30-Day Events | **Enhancement** | `/Admin` |
| Bookings Paging, Sorting, Date-Range Filter & CSV Export | **Enhancement** | `/Admin/Bookings`, `/Admin/Bookings/ExportCsv` |
| Printable Booking Confirmation & Admin Print Sheet | **Enhancement** | `/Booking/Confirmation`, `/Admin/Bookings/Print/{id}` |
| Admin Change Password Page | **Enhancement** | `/Account/ChangePassword` |
| Secure Image Upload for Menu Items & Services | **Enhancement** | `FileUploadService` |
| Custom Branded Error Pages (404, 403, 500) | **Enhancement** | `/Home/StatusCode/{code}`, `/Home/Error` |
| Health Check Endpoint (`/health`) | **Enhancement** | `/health` |
| Response Compression & Static Asset Caching | **Enhancement** | `Program.cs` |
| SEO Basics (`robots.txt`, `sitemap.xml`, Open Graph) | **Enhancement** | `/robots.txt`, `/sitemap.xml` |
| Honeypot & Per-IP Rate Limiting on Public POSTs | **Enhancement** | `BookingController`, `ContactController` |
| One-Command Setup Scripts | **Enhancement** | `scripts/setup.ps1`, `scripts/setup.sh` |

---

## 2. Technology Stack
- **Frontend:** HTML5, CSS3, JavaScript, Bootstrap 5, Bootstrap Icons, Chart.js (all vendored locally in `wwwroot/lib/`), custom SVG favicon, scroll-reveal & interactive animations
- **Backend:** C#, ASP.NET Core 8.0 MVC (Razor Views)
- **Database & ORM:** Microsoft SQL Server (`CateringDB`) via Entity Framework Core 8.0 with Migrations *(plus an optional `DatabaseProvider: Sqlite` Development mode in `appsettings.Development.json` for zero-install local preview)*

---

## 3. Setup in Under 10 Minutes

### Prerequisites
- .NET 8 SDK (`net8.0`)
- Microsoft SQL Server (LocalDB, SQL Server Express/Developer, or Docker `mcr.microsoft.com/mssql/server:2022-latest`)
- Visual Studio 2022+ (optional, for F5 debugging)

### Option A: Windows / Visual Studio 2022+
1. Open `CateringSystem.sln` in Visual Studio 2022+.
2. Right-click `CateringSystem` → **Manage User Secrets** and set:
   ```json
   {
     "AdminSeed": {
       "Password": "<your-local-dev-password>"
     }
   }
   ```
   *(Or run `.\scripts\setup.ps1` in PowerShell, which sets the documented local-dev password `Admin@123` into user-secrets and applies migrations.)*
3. Press **F5** to launch.

### Option B: CLI (`dotnet`)
```powershell
.\scripts\setup.ps1
dotnet run --project src/CateringSystem/CateringSystem.csproj
```

### Two Equivalent Database Paths
1. **EF Core Migrations (default):** `dotnet ef database update --project src/CateringSystem/CateringSystem.csproj`
2. **Idempotent SQL Script:** Run `database/CateringDB.sql` in SQL Server Management Studio (SSMS) or `sqlcmd`.

---

## 4. Local-Development Admin Credentials
- **Login URL:** `/Account/Login` (also linked discreetly in the public footer as *Admin Portal*)
- **Username:** `admin`
- **Local-Dev Password:** `Admin@123` (configured via `dotnet user-secrets` by `scripts/setup.ps1`, **never** committed in `appsettings*.json`; Production startup refuses to run with this password).

---

## 5. Project Structure
```
CateringSystem.sln
├─ database/              # CateringDB.sql, CateringDB_Queries.sql, CateringDB_Backup_Restore.sql
├─ docs/                  # Architecture, DB, Security, User Manual, Viva Q&A, Diagrams (14), Test Report
├─ scripts/               # setup.ps1, setup.sh, run-tests.ps1
├─ src/CateringSystem/    # ASP.NET Core 8.0 MVC application
└─ tests/CateringSystem.Tests/  # xUnit unit & SQL Server integration tests
```

---

## 6. Running Tests
```powershell
# Unit tests only (no SQL Server required):
.\scripts\run-tests.ps1 -UnitOnly

# Full test suite (requires SQL Server LocalDB or CATERING_TEST_CONNECTION):
.\scripts\run-tests.ps1
```
See [`docs/TEST_REPORT.md`](docs/TEST_REPORT.md) for current execution results.

---

## 7. Image & Asset Credits
All visual assets in `src/CateringSystem/wwwroot/images/` (`.jpg` catering/dish photography and `.svg` illustrations) and `wwwroot/favicon.svg` are documented in [`src/CateringSystem/wwwroot/images/CREDITS.md`](src/CateringSystem/wwwroot/images/CREDITS.md).
