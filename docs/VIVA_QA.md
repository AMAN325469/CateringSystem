# Viva Voce Questions & Answers — Catering Management and Online Booking System (BMC-353)

1. **What problem does your project solve?**  
   It digitizes inquiry, package selection, online event booking, status tracking, and administrative operations for a catering business (*Rasoi Royale Catering*), replacing manual phone/register tracking.

2. **Why did you choose ASP.NET Core 8.0 MVC over Web Forms or a separate SPA?**  
   ASP.NET Core 8.0 MVC provides clean separation of concerns (Models, ViewModels, Services, Controllers, Razor Views), built-in anti-forgery, cookie authentication, dependency injection, and server-side Razor encoding without needing a separate Node.js backend.

3. **How does the MVC request lifecycle work in your application?**  
   Requests pass through middleware (`SecurityHeadersMiddleware`, compression, static files, routing, rate limiter, auth) to a thin controller, which binds a ViewModel, invokes an injected service (`IBookingService`, `ICatalogService`, etc.) using `ApplicationDbContext`, and returns a Razor view or PRG redirect.

4. **Why do your controllers bind ViewModels instead of EF Core entities directly?**  
   Binding ViewModels prevents over-posting attacks (e.g., a user injecting `Status=Confirmed` or `BookingId` into form data) and decouples UI validation from database entities.

5. **How many tables are in `CateringDB` and what are they?**  
   Eight singular tables: `Admin`, `Customer`, `Category`, `MenuItem`, `Package`, `Service`, `Booking`, and `ContactMessage`.

6. **What are the relationships in your database and why did you use `DeleteBehavior.Restrict`?**  
   `Customer` 1–N `Booking`, `Package` 1–N `Booking`, and `Category` 1–N `MenuItem`. `DeleteBehavior.Restrict` (`ON DELETE NO ACTION`) prevents accidental cascade deletion of historical bookings or menu items.

7. **How is your database normalized to 3NF?**  
   All attributes are atomic (1NF), every table has a single-column `INT IDENTITY(1,1)` PK (2NF), and non-key attributes depend only on their table's PK (3NF)—e.g., customer details live in `Customer`, not duplicated in `Booking`.

8. **What is `RowVersion` on `Booking` and how does it prevent concurrency bugs?**  
   `RowVersion` is a SQL Server `ROWVERSION` column configured with `.IsRowVersion()`. When two admins open the same booking and one updates it first, the second admin's `RowVersion` no longer matches, throwing `DbUpdateConcurrencyException`, which `BookingService.UpdateStatusAsync` catches and reports cleanly.

9. **How is `BookingReference` generated and guaranteed unique?**  
   `BookingReferenceGenerator` uses `RandomNumberGenerator.GetInt32(1000, 10000)` to create `BMC-yyyyMMdd-NNNN`. `BookingService` checks for collisions in a loop before saving, backed by a unique index `IX_Booking_BookingReference`.

10. **What happens if a returning customer submits a new booking?**  
    Inside a database transaction, `BookingService` looks up `Customer` by lower-cased email. If found, it updates their name/phone and links the new `Booking` to that `CustomerId`; otherwise, it inserts a new `Customer`.

11. **What are the allowed booking status transitions?**  
    Enforced by `BookingStatusRules`: `Pending → Confirmed | Rejected`, `Confirmed → Completed | Rejected`. `Rejected` and `Completed` are final states.

12. **How do you store the `BookingStatus` enum in SQL Server?**  
    Via EF Core's `.HasConversion<string>()` as `NVARCHAR(20)`, paired with a SQL check constraint `CK_Booking_Status`.

13. **How do EF Core migrations and `database/CateringDB.sql` stay in sync?**  
    `database/CateringDB.sql` is generated directly from the EF Core model using `dotnet ef migrations script --idempotent`.

14. **How is the initial Admin account seeded without hardcoding passwords in source code?**  
    `DbSeeder` reads `AdminSeed:Password` from configuration / `dotnet user-secrets` at startup, hashes it with `PasswordHasher<Admin>`, and refuses to start in `Production` if the dev password is used.

15. **What hashing algorithm does `PasswordHasher<Admin>` use?**  
    ASP.NET Core Identity V3 PBKDF2 with HMAC-SHA256, a 128-bit random salt, and 100,000+ iterations.

16. **How does Admin login lockout work?**  
    `AdminAuthService` tracks failed attempts per username in `IMemoryCache` over a 10-minute window and locks the account for 10 minutes after 5 consecutive failures.

17. **How is CSRF (Cross-Site Request Forgery) prevented?**  
    `AutoValidateAntiforgeryTokenAttribute` is registered globally in `Program.cs`, validating anti-forgery tokens on every POST request.

18. **How are file uploads secured?**  
    `FileUploadService` checks extension allow-list (`.jpg`, `.jpeg`, `.png`, `.webp`), `Content-Type`, file magic bytes, and 2 MB max size, saves under a random GUID filename in `wwwroot/uploads/{menu|services}`, and deletes replaced files.

19. **How do you prevent CSV formula injection?**  
    `CsvExportHelper.EscapeCell` prefixes any cell starting with `=`, `+`, `-`, `@`, `\t`, or `\r` with a single quote `'` before RFC 4180 quoting.

20. **How do you prevent XSS (Cross-Site Scripting)?**  
    Razor views automatically HTML-encode all output (`@Model.Prop`), `@Html.Raw` is never used on user input, and `SecurityHeadersMiddleware` sends a strict `Content-Security-Policy`.

21. **What rate limiting and bot protection are implemented?**  
    ASP.NET Core's `AddRateLimiter` limits public POSTs (10/min per IP) and login POSTs (15/min per IP), combined with a hidden honeypot field (`Website`) on booking and contact forms.

22. **Why did you use both client-side and server-side validation?**  
    Client-side validation (`jquery.validate` + unobtrusive + custom `futureortoday` adapter) gives immediate UX feedback, while server-side `ModelState` validation is authoritative and cannot be bypassed.

23. **How does `FutureOrTodayDateAttribute` work?**  
    It implements `ValidationAttribute` for server validation and `IClientModelValidator` to emit `data-val-futureortoday` and `min="yyyy-MM-dd"` attributes for the browser.

24. **Why is `CateringDB` using `SYSUTCDATETIME()` for `CreatedAt`?**  
    Storing UTC timestamps avoids timezone ambiguity across servers and clients, while `EventDate` uses SQL `date` (`DateOnly` in C#) since events are calendar dates.

25. **Why can't an admin delete a Category that has MenuItems or a Package that has Bookings?**  
    `DeleteBehavior.Restrict` at the DB level and explicit checks in `CatalogService` block deletion with a clear message, offering **Deactivate** for Packages instead.

26. **How is the health check endpoint implemented?**  
    `builder.Services.AddHealthChecks().AddDbContextCheck<ApplicationDbContext>("database")` mapped at `/health` verifies live SQL Server connectivity.

27. **What is the difference between DFD Level 0 and DFD Level 1?**  
    DFD Level 0 shows the entire system as a single process (`0.0`) interacting with `Customer`, `Administrator`, and `D1 CateringDB`. DFD Level 1 decomposes `0.0` into 7 balanced processes (`1.0`–`7.0`) and 7 data stores (`D1`–`D7`).

28. **Why are Admin, Service, and ContactMessage standalone in the ERD?**  
    In this schema, bookings reference `Customer` and `Package` (not `Service`), and admins/inquiries do not own foreign keys to other tables, matching the exact 8-entity design.

29. **What enhancements were added beyond the core synopsis?**  
    Booking tracking (`/Booking/Track`), live estimated amount + guest advisory, Chart.js dashboard + 30-day upcoming events, booking search/sort/date-range/CSV export/print, change password, image upload, custom error pages, `/health`, compression, SEO, rate limiting, and setup scripts.

30. **How did you test the application?**  
    36 xUnit unit tests verify domain rules, reference generation, CSV escaping, validators, upload validation, and password hashing (`dotnet test --filter "Category!=Integration"`), alongside a 5-test-class SQL Server integration suite (`SqlServerIntegrationTests.cs`) targeting `CateringDB_Test`.
